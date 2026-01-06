Param(
    [string]$Msys2Root = "C:\msys64",
    [string]$RepoUrl = "https://github.com/jmacd/xdelta.git",
    [string]$SourceDir = "tools\xdelta",
    [string]$OutputPath = "src\DeltaPatch\App\xdelta3.exe",
    [switch]$InstallDeps
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Convert-ToMsysPath {
    Param([string]$Path)
    $full = [System.IO.Path]::GetFullPath($Path)
    $drive = $full.Substring(0, 1).ToLowerInvariant()
    $rest = $full.Substring(2).Replace("\", "/")
    return "/$drive$rest"
}

$bashPath = Join-Path $Msys2Root "usr\bin\bash.exe"
if (-not (Test-Path $bashPath)) {
    throw "MSYS2 not found. Install MSYS2 and ensure bash exists at: $bashPath"
}

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$srcPath = Join-Path $repoRoot $SourceDir
$outputPathResolved = Join-Path $repoRoot $OutputPath

if (-not (Test-Path $srcPath)) {
    New-Item -ItemType Directory -Force $srcPath | Out-Null
}

if (-not (Test-Path (Join-Path $srcPath ".git"))) {
    Write-Host "Cloning xdelta..."
    git clone $RepoUrl $srcPath
} else {
    Write-Host "Updating xdelta..."
    git -C $srcPath pull --ff-only
}

$buildDir = $srcPath
$rootConfigure = Join-Path $srcPath "configure.ac"
$nestedDir = Join-Path $srcPath "xdelta3"
$nestedConfigure = Join-Path $nestedDir "configure.ac"
if (-not (Test-Path $rootConfigure) -and (Test-Path $nestedConfigure)) {
    $buildDir = $nestedDir
}

$msysBuildPath = Convert-ToMsysPath $buildDir
$msysBuildPathEscaped = $msysBuildPath.Replace(" ", "\ ")

if ($InstallDeps) {
    Write-Host "Installing MSYS2 dependencies..."
    & $bashPath -lc "pacman -S --needed --noconfirm mingw-w64-x86_64-gcc make automake autoconf libtool git"
}

Write-Host "Building xdelta3..."
$extraCFlags = "-std=c11 -Dstatic_assert=_Static_assert -DREGRESSION_TEST=0 -DEXTERNAL_COMPRESSION=0 -DXD3_WIN32=1 -DXD3_POSIX=0 -DXD3_STDIO=0 -DSHELL_TESTS=0"

$buildCmd = @(
    "export MSYSTEM=MINGW64",
    "export PATH=/mingw64/bin:/usr/bin",
    "cd $msysBuildPathEscaped",
    "autoreconf -fi",
    "./configure --host=x86_64-w64-mingw32",
    "make clean",
    "make xdelta3 CFLAGS='$extraCFlags'"
) -join " && "

& $bashPath -lc $buildCmd

$candidate1 = Join-Path $buildDir "xdelta3.exe"
$candidate2 = Join-Path $buildDir ".libs\xdelta3.exe"

$builtExe = $null
if (Test-Path $candidate2) {
    $builtExe = $candidate2
} elseif (Test-Path $candidate1) {
    $builtExe = $candidate1
}

if (-not $builtExe) {
    throw "xdelta3.exe was not found after build."
}

$outputDir = Split-Path $outputPathResolved -Parent
if (-not (Test-Path $outputDir)) {
    New-Item -ItemType Directory -Force $outputDir | Out-Null
}

Copy-Item -Path $builtExe -Destination $outputPathResolved -Force
Write-Host "Copied xdelta3.exe to: $outputPathResolved"
