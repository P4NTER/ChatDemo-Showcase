param (
    [string]$EnvArg
)

$RootDir = (Get-Item $PSScriptRoot).Parent.FullName
Set-Location -Path $RootDir
[Environment]::CurrentDirectory = $RootDir

Write-Host "Preparing ChatDemo environment..."

Write-Host "`n[1/4] Loading environment variables..."

if ($EnvArg -eq "release") {
    $envFile = "$RootDir\.env.release"
    if (-Not (Test-Path $envFile)) {
        Write-Host "No .env.release found. Creating from template..."
        Copy-Item "$RootDir\.env.example" -Destination $envFile
    }
    else {
        Write-Host "Using existing .env.release file."
    }
} else {
    $envFile = "$RootDir\.env.development"
    if (-Not (Test-Path $envFile)) {
        Write-Host "No .env.development found. Creating from template..."
        Copy-Item "$RootDir\.env.example" -Destination $envFile
    }
    else {
        Write-Host "Using existing .env.development file."
    }
}


Write-Host "`n[2/4] Generating SSL certificate (if it does not exist)..."
$CertDir = "$RootDir\nginx\certs"
$CertPath = Join-Path $CertDir "localhost.crt"

if (-not (Test-Path $CertPath)) {
    New-Item -ItemType Directory -Force -Path $CertDir | Out-Null
    
    docker run --rm -v "$CertDir`:/certs" alpine/openssl req -new -newkey rsa:2048 -days 365 -nodes -x509 -subj "/CN=localhost" -keyout /certs/localhost.key -out /certs/localhost.crt
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Failed to generate the certificate via Docker. Ensure Docker Desktop is running." -ForegroundColor Red
        Read-Host "Press Enter to continue..."
        exit $LASTEXITCODE
    }
} else {
    Write-Host "Certificate already exists, skipping generation."
}

Write-Host "`n[3/4] Adding Nginx certificate to trusted certificates..."
try {
    $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($CertPath)
    $store = New-Object System.Security.Cryptography.X509Certificates.X509Store('Root', 'CurrentUser')
    $store.Open('ReadOnly')
    $exists = $store.Certificates.Find('FindByThumbprint', $cert.Thumbprint, $false).Count -gt 0
    $store.Close()

    if (-not $exists) {
        Write-Host "Installing certificate..."
        Import-Certificate -FilePath $CertPath -CertStoreLocation 'Cert:\CurrentUser\Root' | Out-Null
    } else {
        Write-Host "Certificate is already trusted, skipping."
    }
} catch {
    Write-Host "A problem occurred with the certificate. Try running the script as Administrator." -ForegroundColor Red
}

Write-Host "`n[4/4] Starting Docker containers..."
docker compose --env-file $envFile up --build -d
if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to start containers. Ensure Docker Desktop is running." -ForegroundColor Red
    Read-Host "Press Enter to continue..."
    exit $LASTEXITCODE
}

Write-Host "`nEnvironment is ready!"