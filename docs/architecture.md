# DeltaPatch Architecture (Draft)

## Goals
- Create and apply binary delta patches for Windows executables.
- Ensure reliability with hash verification and safe file replacement.
- Provide a simple, intuitive WinForms workflow for non-technical users.
- Keep algorithm and packaging modular for future swaps.

## Non-Goals
- Distribution or download of updates over the network.
- In-place patching of running executables without user consent.
- Cross-platform support.

## Layers
- Presentation (WinForms UI): forms, dialogs, progress reporting.
- Application: view models, user workflow orchestration.
- Domain: patch creation/apply logic, manifest, verification.
- Infrastructure: file I/O, hashing, compression, delta algorithm runner.

## Core Components
- IPatchAlgorithm: abstraction for delta creation/apply.
- XDeltaAlgorithm: default implementation using xdelta3 CLI.
- PatchManifest: metadata and integrity info for patch packages.
- PatchPackage: ZIP container with manifest + delta.
- PatchCreatorService: build delta, write manifest, package result.
- PatchApplierService: validate, apply, verify, swap with backup.
- FileSwapService: atomic replace with backup.
- Hashing: SHA-256 helper.

## Patch Package Format
- Container: ZIP
- Files:
  - manifest.json
  - delta.bin
  - signature.sig (optional)

### manifest.json
- AppId: string
- OldVersion: string
- NewVersion: string
- Algorithm: string (e.g., xdelta3)
- Compression: string (e.g., zip)
- OldHash: SHA-256 hex
- NewHash: SHA-256 hex
- FileSizeOld: integer bytes
- FileSizeNew: integer bytes
- CreatedUtc: ISO timestamp

## Create Patch Flow
1) Validate old/new executables and read sizes.
2) Hash old/new with SHA-256.
3) Generate delta with IPatchAlgorithm.
4) Write manifest.json.
5) Zip manifest + delta into patch package.

## Apply Patch Flow
1) Extract patch package to temp.
2) Verify installed exe hash matches manifest OldHash.
3) Apply delta to temp output.
4) Verify output hash equals manifest NewHash.
5) Replace executable atomically with backup.

## WinForms UI (Intuitive Flow)
- MainForm with TabControl:
  - Create Patch tab:
    - Old exe path + Browse
    - New exe path + Browse
    - Output patch path + Browse
    - App Id / Old Version / New Version fields
    - Create button
  - Apply Patch tab:
    - Installed exe path + Browse
    - Patch file path + Browse
    - Apply button
- StatusStrip:
  - Status text
  - Progress bar

## Error Handling
- Validate file existence before running.
- Surface errors in UI with actionable text.
- Keep a backup until verification succeeds.

## Extensibility
- Add new algorithms by implementing IPatchAlgorithm.
- Add signature verification in PatchApplierService.
- Add per-app policies (minimum version, downgrade rules).
