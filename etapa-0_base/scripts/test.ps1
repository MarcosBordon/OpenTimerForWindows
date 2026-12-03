<#
.SYNOPSIS
    Ejecuta todas las pruebas automatizadas. Se detiene si alguna falla.
.EXAMPLE
    .\scripts\test.ps1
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
    Write-Host "==> Ejecutando pruebas ($Configuration)" -ForegroundColor Cyan
    dotnet test --configuration $Configuration --logger 'console;verbosity=normal'
    if ($LASTEXITCODE -ne 0) { throw "Hay pruebas fallidas o errores de compilación (código $LASTEXITCODE)." }

    Write-Host 'Todas las pruebas fueron aprobadas.' -ForegroundColor Green
}
finally {
    Pop-Location
}
