# Arranca un sitio publicado (API + Web) en modo Producción contra SQL Server Express.
#   Demo: base SistemaCPC_Demo (datos ficticios), API en 8100 y Web en 8200; es la que se publica con el túnel HTTPS.
#   Real: base SistemaCPC_Real (datos del Colegio), API en 8101 y Web en 8201; solo se abre en este equipo.
# Uso: powershell -ExecutionPolicy Bypass -File despliegue\iniciar.ps1 -Sitio Demo
# La API corre en segundo plano (registro en C:\SistemaCPC\registros) y la Web en esta ventana: Ctrl+C detiene las dos.
param(
    [Parameter(Mandatory)][ValidateSet('Demo', 'Real')][string]$Sitio,
    [string]$Raiz = 'C:\SistemaCPC',
    [string]$Servidor = '.\SQLEXPRESS01'
)
$ErrorActionPreference = 'Stop'
$puertoApi = if ($Sitio -eq 'Demo') { 8100 } else { 8101 }
$puertoWeb = if ($Sitio -eq 'Demo') { 8200 } else { 8201 }
$base = 'SistemaCPC_' + $Sitio

# Clave que firma los tokens: se genera una vez por sitio y queda en un archivo que solo lee el usuario de Windows.
$secretos = Join-Path $Raiz 'secretos'
New-Item -ItemType Directory -Force $secretos | Out-Null
$archivoClave = Join-Path $secretos ('token-' + $Sitio.ToLower() + '.txt')
if (-not (Test-Path $archivoClave)) {
    $bytes = New-Object byte[] 48
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    Set-Content -Path $archivoClave -Value ([Convert]::ToBase64String($bytes)) -NoNewline -Encoding ascii
    icacls $secretos /inheritance:r /grant:r ($env:USERDOMAIN + '\' + $env:USERNAME + ':(OI)(CI)F') | Out-Null
    Write-Host ('Clave del token generada en ' + $archivoClave)
}

New-Item -ItemType Directory -Force (Join-Path $Raiz 'registros') | Out-Null
$registroApi = Join-Path $Raiz ('registros\api-' + $Sitio.ToLower() + '.log')

# Variables de la API (solo para este proceso y sus hijos; no quedan en el sistema)
$env:ASPNETCORE_ENVIRONMENT = 'Production'
$env:ASPNETCORE_URLS = 'http://localhost:' + $puertoApi
$env:ConnectionStrings__CpcConexion = 'Server=' + $Servidor + ';Database=' + $base + ';Trusted_Connection=True;TrustServerCertificate=True'
$env:Token__Clave = (Get-Content $archivoClave -Raw).Trim()
$env:DatosDemo = if ($Sitio -eq 'Demo') { 'true' } else { 'false' }

$api = Start-Process dotnet -ArgumentList 'SistemaCPC.Api.dll' -WorkingDirectory (Join-Path $Raiz 'api') -RedirectStandardOutput $registroApi -RedirectStandardError ($registroApi + '.err') -WindowStyle Hidden -PassThru

# La Web no necesita la base ni la clave del token
Remove-Item Env:ConnectionStrings__CpcConexion, Env:Token__Clave, Env:DatosDemo
$env:ASPNETCORE_URLS = 'http://localhost:' + $puertoWeb
$env:ApiUrl = 'http://localhost:' + $puertoApi + '/'
$env:ClavesDeSesion = Join-Path $Raiz ('claves-de-sesion\' + $Sitio.ToLower())

Write-Host ('Sitio ' + $Sitio + ': API http://localhost:' + $puertoApi + ' (proceso ' + $api.Id + '), Web http://localhost:' + $puertoWeb)
try {
    Push-Location (Join-Path $Raiz 'web')
    dotnet SistemaCPC.Web.dll
} finally {
    Pop-Location
    if (-not $api.HasExited) { Stop-Process -Id $api.Id -Force }
    Write-Host ('Sitio ' + $Sitio + ' detenido.')
}
