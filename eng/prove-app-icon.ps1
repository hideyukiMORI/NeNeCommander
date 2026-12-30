[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $ApplicationDirectory,
    [Parameter(Mandatory)] [string] $IconDirectory,
    [Parameter(Mandatory)] [string] $OutputDirectory
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$source = Join-Path $root 'docs/design/app-icon.svg'
$tool = Join-Path $PSScriptRoot 'render-app-icon.ps1'
if (Test-Path -LiteralPath $OutputDirectory) { throw 'Choose a new proof directory.' }
$proof = (New-Item -ItemType Directory -Path $OutputDirectory).FullName
& $tool -Source $source -OutputDirectory $proof

function Assert-IconImage {
    param([Drawing.Bitmap] $Image, [int] $Size)
    $middle = $Size / 2
    if ($Image.Width -ne $Size -or $Image.Height -ne $Size -or
        $Image.GetPixel(0, 0).A -eq 255 -or $Image.GetPixel($middle, 0).Name -ne 'ff1a1917' -or
        $Image.GetPixel([int]($Size / 4), $middle).Name -ne 'ffd08c3f' -or
        $Image.GetPixel([int]($Size * 0.82), $middle).Name -ne 'fff5f2eb') {
        throw "Wrong size, corner, background or pane color at $Size px."
    }
}

$logos = [ordered]@{ 'StoreLogo.png' = 50; 'Square44x44Logo.png' = 44; 'Square150x150Logo.png' = 150 }
foreach ($name in @('NeNeCommander.ico') + @($logos.Keys)) {
    $built = Join-Path $IconDirectory $name
    if ((Get-FileHash -LiteralPath $built).Hash -cne (Get-FileHash -LiteralPath (Join-Path $proof $name)).Hash) {
        throw "Built icon differs from current source: $name."
    }
    if ($logos.Contains($name)) {
        $image = [Drawing.Bitmap]::new((Get-Item -LiteralPath $built).FullName)
        try { Assert-IconImage $image $logos[$name] } finally { $image.Dispose() }
    }
}

# Check native extraction from both deployment files against the generated ICO.
# Resolve paths first because drawing APIs use the process working directory.
$ico = (Get-Item -LiteralPath (Join-Path $proof 'NeNeCommander.ico')).FullName
$sizes = @(16, 20, 24, 32, 40, 48, 64, 96, 128, 256)
$bytes = [IO.File]::ReadAllBytes($ico)
if ([BitConverter]::ToUInt16($bytes, 4) -ne $sizes.Count) { throw 'Unexpected frame count.' }
foreach ($name in 'NeNeCommander.App.exe', 'NeNeCommander.App.dll') {
    $binary = (Get-Item -LiteralPath (Join-Path $ApplicationDirectory $name)).FullName
    for ($i = 0; $i -lt $sizes.Count; $i++) {
        $size = $sizes[$i]
        if ($bytes[6 + 16 * $i] -ne $size % 256 -or $bytes[7 + 16 * $i] -ne $size % 256) {
            throw "Incorrect icon directory at $size px."
        }
        $wanted = [Drawing.Icon]::ExtractIcon($ico, 0, $size)
        $actual = [Drawing.Icon]::ExtractIcon($binary, 0, $size)
        try {
            if ($null -eq $wanted -or $null -eq $actual) { throw "Missing icon in $name at $size px." }
            $image = $actual.ToBitmap()
            $expected = $wanted.ToBitmap()
            try {
                Assert-IconImage $image $size
                for ($y = 0; $y -lt $size; $y++) {
                    for ($x = 0; $x -lt $size; $x++) {
                        if ($image.GetPixel($x, $y).ToArgb() -ne $expected.GetPixel($x, $y).ToArgb()) {
                            throw "Unexpected $name icon pixel at $size px ($x, $y)."
                        }
                    }
                }
            } finally { $image.Dispose(); $expected.Dispose() }
        } finally {
            if ($null -ne $actual) { $actual.Dispose() }
            if ($null -ne $wanted) { $wanted.Dispose() }
        }
    }
    Write-Host "$name matched at $($sizes.Count) sizes."
}

$text = Get-Content -LiteralPath $source -Raw
$cases = @(
    @('viewBox="0 0 256 256"', 'viewBox="0 0 16 16"', 'Unexpected application icon canvas.'),
    @('<path ', '<path transform="scale(2)" ', 'Unexpected icon element: path.'),
    @('#D08C3F', 'none', 'Expected an opaque icon color.'),
    @('M44 32', 'M444 32', 'Icon geometry outside canvas.')
)
foreach ($case in $cases) {
    $bad = Join-Path $proof 'invalid.svg'
    [IO.File]::WriteAllText($bad, $text.Replace($case[0], $case[1]))
    try { & $tool -Source $bad -OutputDirectory (Join-Path $proof 'invalid') }
    catch {
        if ($_.Exception.Message -cne $case[2]) { throw }
        if (Test-Path -LiteralPath (Join-Path $proof 'invalid')) { throw 'Invalid SVG wrote output.' }
        continue
    }
    throw "Accepted invalid icon: $($case[1])."
}
Write-Host 'All three package images, byte parity and four rejection checks passed.'
