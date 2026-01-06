# DeltaPatch

DeltaPatch is a Windows WinForms application for creating and applying binary delta patches for files and folders. It uses the xdelta3 CLI as the default algorithm and packages patches as ZIP-based `.dpatch` files with a manifest and optional signature.

## Features
- Create and apply delta patches for single files or entire folders.
- SHA-256 hashing to validate old/new inputs before apply.
- Optional RSA-SHA256 signing and signature verification.
- Dry-run apply mode (validation without writing changes).
- Safe replace with backup and optional reboot scheduling for locked files.
- Event log with export and patch history with export.
- Portable settings stored next to the executable.
- Optional WinForms dark theme with restart apply.
- Automatic xdelta3 discovery and verification on startup.

## Requirements
- Windows 10/11
- .NET 10 runtime (or SDK for building)
- xdelta3.exe (bundled next to the app, on PATH, or selected in the UI)

## Quick Start
Build the solution:
```
dotnet build DeltaPatch.sln -c Debug
```
Run the app:
```
dotnet run --project src/DeltaPatch/App
```

## Release Build (Publish + Zip)
Create a release build:
```
dotnet publish src/DeltaPatch/App -c Release -o artifacts/publish
```
Package the output:
```
Compress-Archive -Path artifacts/publish/* -DestinationPath artifacts/release/DeltaPatch.zip
```

## Using the App

### Create Patch
1) Select **Mode**:
   - File: patch a single file.
   - Folder: patch all files in a directory tree.
2) Choose Old and New paths.
3) Choose output `.dpatch` path.
4) Optional: enter App Id and version values.
5) Optional: enable **Sign patch** and provide a signing key (PFX/P12 or PEM).
6) Click **Create Patch**.

### Apply Patch
1) Select **Mode** (File or Folder).
2) Choose the installed file or folder.
3) Select the `.dpatch` file.
4) Optional: enable **Verify signature** and provide a public key (CER/CRT/PEM or PFX/P12).
5) Optional: enable **Dry run** to validate without changes.
6) Optional: disable **Allow reboot scheduling** if you do not want pending replacements.
7) Click **Apply Patch**.

### Logs and History
- The Event Log shows timestamps and progress messages.
- **Export log** writes the UI log to a file.
- **Export history** writes patch history entries to JSONL.
- History is stored alongside the executable in `patch-history.jsonl`.

## xdelta3 Discovery
On startup the app:
1) Checks `%LocalAppData%\DeltaPatch\xdelta-path.txt`.
2) Checks for `xdelta3.exe` next to the app.
3) Checks PATH.

It also runs a small encode/decode verification to ensure the binary is usable.

### Building xdelta3 from Source
Use `scripts/build-xdelta.ps1`. It expects MSYS2 (MinGW64) with:
- autoconf
- automake
- libtool
- make
- git
- mingw-w64-x86_64-gcc

Example packages:
```
pacman -S --needed base-devel git autoconf automake libtool mingw-w64-x86_64-gcc
```

## Patch Package Format
Patch files use a ZIP container with these entries:
- `manifest.json`
- `signature.sig` (optional)
- `delta.bin` (single-file patches)
- `delta/<relative>.delta` (folder patches)
- `content/<relative>` (added files in folder patches)

### Manifest (manifest.json)
Key fields:
- `FormatVersion`
- `AppId`, `OldVersion`, `NewVersion`
- `Algorithm` (xdelta3)
- `Compression` (zip)
- `CreatedUtc`
- `IsDirectoryPatch`
- `Architecture`
- `Entries` (per-file actions)

Each entry includes:
- `RelativePath`
- `Action` (Patch, Add, Delete)
- `ContentPath` (delta or content path inside the package)
- `OldHash`, `NewHash`
- `FileSizeOld`, `FileSizeNew`
- `IsExecutable`, `Architecture`

## Signing and Verification
- Signing uses RSA-SHA256 on `manifest.json`.
- Supported private keys: `.pfx`, `.p12`, `.pem` (encrypted or not).
- Supported public keys: `.cer`, `.crt`, `.pem`, `.pfx`, `.p12`.
- Signatures are stored as base64 in `signature.sig`.

## Project Layout
- `src/DeltaPatch/Core`: core patching logic and models.
- `src/DeltaPatch/App`: WinForms UI and view models.
- `scripts/build-xdelta.ps1`: build xdelta3 from source.
- `docs/architecture.md`: design notes and architecture overview.

## Troubleshooting
- **xdelta3 missing**: use the Browse or Build buttons on startup.
- **Signature verify failed**: ensure the correct public key is provided.
- **Hash mismatch**: confirm the installed file matches the expected version.
- **File in use**: enable reboot scheduling or close the app and retry.
