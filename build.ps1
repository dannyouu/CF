$ErrorActionPreference = "Stop"

Write-Host "Removing generated folders..."
Get-ChildItem -Path $PSScriptRoot -Recurse -Directory -Force |
    Where-Object { $_.Name -in @("bin", "obj", ".vs", "artifacts") } |
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

Push-Location $PSScriptRoot
try {
    dotnet restore .\CF.sln
    dotnet build .\CF.sln --configuration Debug --no-restore
    dotnet test .\CF.sln --configuration Debug --no-build
}
finally {
    Pop-Location
}
