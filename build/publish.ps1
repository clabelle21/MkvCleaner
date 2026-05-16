# publish.ps1

# Get the directory this script lives in
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Solution root is parent of /build
$SolutionRoot = Resolve-Path (Join-Path $ScriptDir "..")

# Project directory
$ProjectDir = Join-Path $SolutionRoot "MkvCleaner"

# Published binary path
$PublishedBinary = Join-Path `
    $ProjectDir `
    "bin\Release\net8.0\linux-musl-x64\publish\MkvCleaner"

# Docker app destination
$DestinationDir = "D:\MediaServer\Services\MkvProcessor\app"

# Destination file path
$DestinationFile = Join-Path $DestinationDir "MkvCleaner"

Write-Host "Solution Root:     $SolutionRoot"
Write-Host "Project Directory: $ProjectDir"

# Ensure project exists
if (!(Test-Path $ProjectDir)) {
    Write-Error "Project directory not found: $ProjectDir"
    exit 1
}

# Ensure destination exists
if (!(Test-Path $DestinationDir)) {
    Write-Host "Creating destination directory..."
    New-Item -ItemType Directory -Path $DestinationDir -Force | Out-Null
}

Push-Location $ProjectDir

try {
    Write-Host ""
    Write-Host "Publishing MkvCleaner..."

    dotnet publish `
        -c Release `
        -r linux-musl-x64 `
        --self-contained true `
        -p:PublishSingleFile=true

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }

    Write-Host ""
    Write-Host "Publish completed successfully."

    # Verify published binary exists
    if (!(Test-Path $PublishedBinary)) {
        throw "Published binary not found: $PublishedBinary"
    }

    Write-Host ""
    Write-Host "Copying binary to Docker app directory..."

    Copy-Item `
        -Path $PublishedBinary `
        -Destination $DestinationFile `
        -Force

    Write-Host "Copied successfully:"
    Write-Host "$DestinationFile"
}
finally {
    Pop-Location
}