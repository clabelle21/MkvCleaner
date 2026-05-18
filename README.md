# MkvCleaner

Custom MKV post-processing utility built in C#/.NET for automated media cleanup in a Docker-based media server stack.

`MkvCleaner` is designed to integrate with:
- Sonarr
- Radarr
- MKVToolNix
- Docker-based Linux containers

The tool automatically cleans imported `.mkv` files by:
- removing non-English audio tracks
- removing non-English subtitle tracks
- stripping chapter metadata
- stripping global tags
- rebuilding the container with optimized track selection

---

# Features

- Built with .NET 8
- Linux-compatible self-contained executable
- Docker-friendly
- Detailed console + file logging
- Safe processing via temporary file replacement
- Command-line configurable
- Designed for automated execution from Sonarr/Radarr custom scripts

---

# Architecture

## High-Level Flow

```text
Sonarr/Radarr Import
        ↓
Custom Shell Script Trigger
        ↓
docker exec mkvprocessor /app/MkvCleaner
        ↓
MkvCleaner
        ↓
mkvmerge (MKVToolNix)
        ↓
Optimized MKV File
```

---

# Project Structure

```text
MkvCleaner/
│
├── Program.cs
├── MkvCleanerRequest.cs
├── MkvMergeClient.cs
├── MkvMergeOptions.cs
├── Logging/
│   ├── FileLogger.cs
│   └── FileLoggerProvider.cs
│
├── build/
│   └── publish.ps1
│
└── bin/
```

---

# Dependencies

| Dependency | Purpose |
|---|---|
| .NET 8 | Runtime |
| System.CommandLine | CLI parsing |
| Microsoft.Extensions.Logging | Logging abstraction |
| MKVToolNix | MKV processing |
| mkvmerge | MKV rebuilding |

---

# Processing Workflow

## File Safety Strategy

The original file is never modified directly.

### Workflow

1. Original file renamed to temporary file
2. `mkvmerge` generates cleaned replacement file
3. Temporary file deleted on success
4. Original restored on failure

---

# Logging

## Console Logging

Uses:

```csharp
builder.AddSimpleConsole(...)
```

Configured for:
- single-line logs
- timestamps
- Docker-friendly output

## File Logging

Logs are written to:

```text
/logs/mkvcleaner.log
```

Docker volume mapping:

```yaml
- ./MkvProcessor/logs:/logs
```

---

# Command Line Usage

## Basic Usage

```sh
MkvCleaner "/tv/file.mkv"
```

Uses default behavior:
- strip non-English audio
- strip non-English subtitles
- strip chapters
- strip global tags

## Full Example

```sh
MkvCleaner "/tv/file.mkv" \
  --strip-non-english-audio \
  --strip-non-english-subtitles \
  --strip-chapters \
  --strip-global-tags
```

---

# Command Line Arguments

| Argument | Description | Default |
|---|---|---|
| `file` | Path to MKV file | Required |
| `mkvMergePath` | Path to mkvmerge executable | `mkvmerge` |
| `--strip-non-english-audio` | Remove non-English audio tracks | `true` |
| `--strip-non-english-subtitles` | Remove non-English subtitles | `true` |
| `--strip-chapters` | Remove chapter metadata | `true` |
| `--strip-global-tags` | Remove MKV global tags | `true` |

---

# Docker Integration

## MkvProcessor Container

Example compose section:

```yaml
mkvprocessor:
  build:
    context: ./MkvProcessor
  container_name: mkvprocessor
  volumes:
    - "/e/TV Shows:/tv"
    - "/e/Movies:/movies"
    - ./MkvProcessor/logs:/logs
```

---

# Sonarr Integration

## Custom Script

```sh
#!/bin/sh

if [ -z "$sonarr_episodefile_path" ]; then
  exit 0
fi

docker exec mkvprocessor \
  /app/MkvCleaner \
  "$sonarr_episodefile_path"
```

---

# Radarr Integration

Equivalent Radarr variable:

```sh
$radarr_moviefile_path
```

Example:

```sh
docker exec mkvprocessor \
  /app/MkvCleaner \
  "$radarr_moviefile_path"
```

---

# Publishing

## Linux Self-Contained Build

```pwsh
dotnet publish `
  -c Release `
  -r linux-musl-x64 `
  --self-contained true `
  -p:PublishSingleFile=true
```

Produces:
- single Linux executable
- no runtime dependency required inside container

---

# Automated Publishing Script

`build/publish.ps1`

Responsibilities:
- publish Linux binary
- verify output exists
- copy executable into Docker app directory
- overwrite existing binary

## Destination

Published executable copied to:

```text
D:\MediaServer\Services\MkvProcessor\app\MkvCleaner
```

---

# Running Locally in Container

## Open Shell

```pwsh
docker exec -it mkvprocessor sh
```

## Manual Test

```sh
/app/MkvCleaner "/tv/test.mkv"
```

---

# Error Handling

The application:
- validates file existence
- validates mkvmerge availability
- restores original file on failure
- logs full exception details

---

# Design Decisions

## Why Dedicated Container?

Advantages:
- isolates MKVToolNix dependencies
- keeps Sonarr/Radarr containers clean
- easier upgrades
- easier debugging
- reusable by both Sonarr and Radarr

---

## Why C# Instead of Shell Script?

Advantages:
- stronger typing
- structured logging
- easier testing
- better maintainability
- reusable domain models
- easier future expansion

---

# Future Improvements

Potential enhancements:
- parallel processing queue
- track language preference configuration
- audio codec conversion
- subtitle conversion
- HDR metadata preservation
- healthcheck endpoint
- retry system
- webhook notifications
- metrics/dashboard integration
