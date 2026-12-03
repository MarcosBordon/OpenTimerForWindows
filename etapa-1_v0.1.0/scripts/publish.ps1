<#
.SYNOPSIS
    Ejecuta las pruebas, publica el ejecutable portable (self-contained, single-file, win-x64)
    y verifica el artefacto generado.
.EXAMPLE
    .\scripts\publish.ps1 -Version 1.0.0
#>
[CmdletBinding()]
param(
    [string]$Version = '0.1.0',
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\PresentationTimer.App\PresentationTimer.App.csproj'
$output = Join-Path $root "releases\v$Version"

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

    $extra = Get-ChildItem $output -File | Where-Object { $_.Name -ne 'PresentationTimer.exe' }
    if ($extra) {
        Write-Warning ("Archivos adicionales en la carpeta de distribución: " + ($extra.Name -join ', '))
    }

    $hash = Get-FileHash $exe -Algorithm SHA256
    "$($hash.Hash)  PresentationTimer.exe" | Set-Content -Path (Join-Path $output 'SHA256.txt') -Encoding ascii

    $sizeMb = [math]::Round((Get-Item $exe).Length / 1MB, 1)
    Write-Host "Publicación correcta: $exe ($sizeMb MB)" -ForegroundColor Green
    Write-Host "SHA256: $($hash.Hash)"
}
finally {
    Pop-Location
}
