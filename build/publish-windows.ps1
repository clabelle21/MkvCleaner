# publish-windows.ps1
# location in path has actually been changed from "C:Program Files\MkcCleaner" to "D:\repos\MkvCleaner\MkvCleaner\bin\Release\net8.0\win-x64" due to permission issues with logging
# must run as admin in order for copy/move/delete operations to succeed

# Get the directory this script lives in
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Solution root is parent of /build
$SolutionRoot = Resolve-Path (Join-Path $ScriptDir "..")

# Project directory
$ProjectDir = Join-Path $SolutionRoot "MkvCleaner"

# Publish directory
$PublishDir = Join-Path `
    $ProjectDir `
    "bin\Release\net8.0\win-x64\publish"

# Destination directory
$DestinationDir = "C:\Program Files\MkvCleaner"

Write-Host "Solution Root:     $SolutionRoot"
Write-Host "Project Directory: $ProjectDir"

if (!(Test-Path $ProjectDir)) {
    Write-Error "Project directory not found: $ProjectDir"
    exit 1
}

Push-Location $ProjectDir

try {
    Write-Host ""
    Write-Host "Publishing Windows version..."

    dotnet publish `
        -c Release `
        -r win-x64 `
        --self-contained false

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }

    if (!(Test-Path $PublishDir)) {
        throw "Publish directory not found: $PublishDir"
    }

    Write-Host ""
    Write-Host "Copying publish directory..."

    if (Test-Path $DestinationDir) {
        Remove-Item $DestinationDir -Recurse -Force
    }

    Copy-Item `
        -Path $PublishDir `
        -Destination $DestinationDir `
        -Recurse

    Write-Host ""
    Write-Host "Publish complete."
    Write-Host "Executable:"
    Write-Host (Join-Path $DestinationDir "MkvCleaner.exe")
}
finally {
    Pop-Location
}