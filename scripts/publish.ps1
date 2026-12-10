<#
.SYNOPSIS
    Ejecuta las pruebas, publica el ejecutable portable (self-contained, single-file, win-x64),
    verifica el artefacto y, con -Installer, genera el instalador con Inno Setup 7.
.EXAMPLE
    .\scripts\publish.ps1 -Version 1.0.0
    .\scripts\publish.ps1 -Version 1.0.0 -Installer
#>
[CmdletBinding()]
param(
    [string]$Version = '1.0.0',
    [switch]$SkipTests,
    [switch]$Installer
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\PresentationTimer.App\PresentationTimer.App.csproj'
$output = Join-Path $root "releases\v$Version"

function Find-Iscc {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 7\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 7\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 7\ISCC.exe'),
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe')
    )
    $found = $candidates | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    if (-not $found) {
        $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($cmd) { $found = $cmd.Source }
    }
    return $found
}

Push-Location $root
try {
    if (-not $SkipTests) {
        & (Join-Path $PSScriptRoot 'test.ps1') -Configuration Release
    }

    if (Test-Path $output) { Remove-Item $output -Recurse -Force }

    Write-Host "==> Publicando v$Version (win-x64, self-contained, single-file)" -ForegroundColor Cyan
    dotnet publish $project `
        --configuration Release `
        --runtime win-x64 `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:Version=$Version `
        --output $output
    if ($LASTEXITCODE -ne 0) { throw "Falló la publicación (código $LASTEXITCODE)." }

    $exe = Join-Path $output 'PresentationTimer.exe'
    if (-not (Test-Path $exe)) { throw 'No se generó PresentationTimer.exe.' }

    $hash = Get-FileHash $exe -Algorithm SHA256
    "$($hash.Hash)  PresentationTimer.exe" | Set-Content -Path (Join-Path $output 'SHA256.txt') -Encoding ascii
    Write-Host "Publicación correcta: $exe" -ForegroundColor Green

    if ($Installer) {
        $iscc = Find-Iscc
        if (-not $iscc) { throw 'No se encontró ISCC.exe. Instale Inno Setup 7 (instalación por usuario).' }

        Write-Host "==> Generando instalador con $iscc" -ForegroundColor Cyan
        & $iscc "/DAppVersion=$Version" (Join-Path $root 'PresentationTimer.iss')
        if ($LASTEXITCODE -ne 0) { throw "Falló Inno Setup (código $LASTEXITCODE)." }

        $setup = Join-Path $root "releases\installer\PresentationTimer-Setup-$Version.exe"
        if (-not (Test-Path $setup)) { throw 'No se generó el instalador.' }

        $setupHash = Get-FileHash $setup -Algorithm SHA256
        "$($setupHash.Hash)  PresentationTimer-Setup-$Version.exe" |
            Set-Content -Path (Join-Path $root 'releases\installer\SHA256.txt') -Encoding ascii
        Write-Host "Instalador correcto: $setup" -ForegroundColor Green
    }
}
finally {
    Pop-Location
}
