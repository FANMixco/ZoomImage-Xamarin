param([Parameter(Mandatory)][string]$Directory)
$ErrorActionPreference = 'Stop'
$packages = @(Get-ChildItem -LiteralPath $Directory -Filter '*.nupkg' -File)
if ($packages.Count -ne 1) { throw 'Expected exactly one NuGet package.' }
$zip = [IO.Compression.ZipFile]::OpenRead($packages[0].FullName)
try {
    $reader = [IO.StreamReader]::new($zip.GetEntry('ZoomImage-Xamarin.nuspec').Open())
    try { [xml]$spec = $reader.ReadToEnd() } finally { $reader.Dispose() }
    $metadata = $spec.package.metadata
    if ($metadata.id -cne 'ZoomImage-Xamarin') { throw 'Unexpected package ID.' }
    $version = $metadata.version
    if ($env:GITHUB_EVENT_NAME -eq 'release' -and $env:GITHUB_REF_NAME -cne "v$version") {
        throw "Expected release tag v$version."
    }
    $lib = 'lib/net11.0-android37.0'
    $archives = @($zip.Entries | Where-Object { $_.Name -like '*.aar' })
    if ($archives.Count -ne 1 -or $archives[0].FullName -notlike "$lib/zoomage-*.aar" -or
        $archives[0].Name -eq 'zoomage-1.3.1.aar' -or !$zip.GetEntry("$lib/ZoomImage-Xamarin.dll")) {
        throw 'Expected the .NET Android binding DLL and exactly one upgraded Zoomage AAR.'
    }
    Write-Host "Verified ZoomImage-Xamarin $version with $($archives[0].Name)"
} finally {
    $zip.Dispose()
}
