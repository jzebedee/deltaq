<#
.SYNOPSIS
  Fuzz DeltaQ with SharpFuzz + libFuzzer (libfuzzer-dotnet).

.EXAMPLE
  pwsh fuzz/fuzz.ps1 -Target ldss -Seconds 1800

  Targets: sais, gosais, ldss (suffix sorts checked by sufcheck, a pairwise suffix comparison and an independent
  implementation), bsdiff (create/apply round trip) and bspatch (malformed patches must be rejected cleanly). Crash, timeout and OOM inputs land in fuzz/findings/<target>/;
  replay one (uninstrumented build; instrumented assemblies only run under libFuzzer) with:
    dotnet run --project fuzz/DeltaQ.Fuzzing -c Release -- <target> <file-or-directory>
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("sais", "gosais", "ldss", "bsdiff", "bspatch")]
    [string]$Target,
    [int]$Seconds = 1800,
    [int]$Timeout = 10,
    [int]$MaxLen = 65536,
    [switch]$NoBuild
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
$repo = Split-Path $root -Parent
$out = Join-Path $root "out"
$tools = Join-Path $root "tools"
$libFuzzerVersion = "v2025.05.02.0904"
$libFuzzer = Join-Path $tools "libfuzzer-dotnet-windows.exe"

if (-not (Test-Path $libFuzzer)) {
    New-Item -ItemType Directory -Force $tools | Out-Null
    Invoke-WebRequest "https://github.com/Metalnem/libfuzzer-dotnet/releases/download/$libFuzzerVersion/libfuzzer-dotnet-windows.exe" -OutFile $libFuzzer
}

if (-not $NoBuild) {
    if (Test-Path $out) { Remove-Item -Recurse -Force $out }
    dotnet tool restore --tool-manifest (Join-Path $repo ".config/dotnet-tools.json")
    if ($LASTEXITCODE -ne 0) { throw "dotnet tool restore failed" }
    dotnet publish (Join-Path $root "DeltaQ.Fuzzing/DeltaQ.Fuzzing.csproj") -c Release -o $out
    if ($LASTEXITCODE -ne 0) { throw "publish failed" }

    # Instrument the code under test; the harness itself and third-party libraries stay uninstrumented
    Get-ChildItem $out -Filter "DeltaQ.*.dll" | Where-Object Name -ne "DeltaQ.Fuzzing.dll" | ForEach-Object {
        Write-Output "Instrumenting $($_.Name)"
        dotnet tool run sharpfuzz $_.FullName
        if ($LASTEXITCODE -ne 0) { throw "sharpfuzz failed on $($_.Name)" }
    }
}

# Working corpus starts from the committed seeds and keeps everything libFuzzer adds
$seedKind = switch ($Target) { "bsdiff" { "bsdiff" } "bspatch" { "bspatch" } default { "suffixsort" } }
$corpus = Join-Path $root "corpus/$Target"
New-Item -ItemType Directory -Force $corpus | Out-Null
Copy-Item (Join-Path $root "seeds/$seedKind/*") $corpus -Force
$findings = Join-Path $root "findings/$Target"
New-Item -ItemType Directory -Force $findings | Out-Null

& $libFuzzer `
    "-max_total_time=$Seconds" "-timeout=$Timeout" "-max_len=$MaxLen" "-rss_limit_mb=4096" `
    "-artifact_prefix=$findings/" `
    "--target_path=$(Join-Path $out 'DeltaQ.Fuzzing.exe')" "--target_arg=$Target" `
    $corpus
exit $LASTEXITCODE
