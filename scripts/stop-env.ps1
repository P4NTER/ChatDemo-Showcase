$RootDir = (Get-Item $PSScriptRoot).Parent.FullName
Set-Location -Path $RootDir
[Environment]::CurrentDirectory = $RootDir

Write-Host "Stopping ChatDemo environment..."

if (Test-Path "$RootDir\.env.development") {
    $envFile = "$RootDir\.env.development"
} elseif (Test-Path "$RootDir\.env.release") {
    $envFile = "$RootDir\.env.release"
}  
else {
    $envFile = "$RootDir\.env.example"
}

docker compose --env-file $envFile down

Write-Host "`nEnvironment stopped!"