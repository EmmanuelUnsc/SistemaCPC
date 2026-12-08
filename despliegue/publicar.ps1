# Publica la API y la Web en modo Release en C:\SistemaCPC (fuera del repositorio).
# Uso: powershell -ExecutionPolicy Bypass -File despliegue\publicar.ps1
param([string]$Destino = 'C:\SistemaCPC')
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent

foreach ($p in @(@{Proyecto = 'SistemaCPC.Api'; Carpeta = 'api'}, @{Proyecto = 'SistemaCPC.Web'; Carpeta = 'web'})) {
    $salida = Join-Path $Destino $p.Carpeta
    Write-Host ('Publicando ' + $p.Proyecto + ' en ' + $salida)
    dotnet publish (Join-Path $repo ($p.Proyecto + '\' + $p.Proyecto + '.csproj')) -c Release -o $salida --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw ('No se pudo publicar ' + $p.Proyecto) }
}
Write-Host 'Publicación lista.'
