#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Genera reporte de cobertura de código para Shop.Api
.DESCRIPTION
    Ejecuta los tests con cobertura, genera reportes HTML y abre el resultado en el navegador
.EXAMPLE
    .\generate-coverage.ps1
#>

Write-Host "🧪 Ejecutando tests con cobertura..." -ForegroundColor Cyan
dotnet test --collect:"XPlat Code Coverage" --logger "console;verbosity=minimal"

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Los tests fallaron. Abortando..." -ForegroundColor Red
    exit 1
}

Write-Host "`n📊 Generando reporte HTML..." -ForegroundColor Cyan
reportgenerator `
    -reports:".\Shop.Api.Tests\TestResults\**\coverage.cobertura.xml" `
    -targetdir:".\CoverageReport" `
    -reporttypes:"Html;Badges;JsonSummary"

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error generando reporte. ¿Está instalado reportgenerator?" -ForegroundColor Red
    Write-Host "💡 Instalar con: dotnet tool install --global dotnet-reportgenerator-globaltool" -ForegroundColor Yellow
    exit 1
}

# Leer resumen
$summary = Get-Content ".\CoverageReport\Summary.json" | ConvertFrom-Json
$lineCoverage = $summary.summary.linecoverage
$branchCoverage = $summary.summary.branchcoverage
$methodCoverage = $summary.summary.methodcoverage

Write-Host "`n✅ Reporte generado exitosamente!" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Gray
Write-Host "📈 Cobertura de Líneas:  $lineCoverage%" -ForegroundColor White
Write-Host "🌳 Cobertura de Ramas:   $branchCoverage%" -ForegroundColor White
Write-Host "🔧 Cobertura de Métodos: $methodCoverage%" -ForegroundColor White
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Gray

Write-Host "`n🌐 Abriendo reporte en navegador..." -ForegroundColor Cyan
Start-Process ".\CoverageReport\index.html"

Write-Host "✨ ¡Listo! Revisa el reporte en tu navegador." -ForegroundColor Green
