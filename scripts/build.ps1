<#
.SYNOPSIS
    Restaura dependencias y compila la solución. Se detiene ante cualquier error.
.EXAMPLE
    .\scripts\build.ps1
    .\scripts\build.ps1 -Configuration Release
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    Write-Host '==> Restaurando dependencias' -ForegroundColor Cyan
    dotnet restore
    if ($LASTEXITCODE -ne 0) { throw "Falló dotnet restore (código $LASTEXITCODE)." }

    Write-Host "==> Compilando ($Configuration)" -ForegroundColor Cyan
    dotnet build --configuration $Configuration --no-restore
    if ($LASTEXITCODE -ne 0) { throw "Falló la compilación (código $LASTEXITCODE)." }

    Write-Host 'Compilación exitosa.' -ForegroundColor Green
}
finally {
    Pop-Location
}
