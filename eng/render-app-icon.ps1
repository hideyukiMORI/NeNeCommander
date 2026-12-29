[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Source,
    [Parameter(Mandatory)] [string] $OutputDirectory
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore

# This is the approved tile and two filled paths, not a general SVG loader.
# Accept no embedded resources, external references, styles or transforms.
function Assert-IconElement {
    param([Xml.XmlElement] $Node, [string] $Name, [string[]] $Attributes)
    if ($Node.Name -cne $Name -or $Node.NamespaceURI -cne 'http://www.w3.org/2000/svg' -or
        $Node.Attributes.Count -ne $Attributes.Count -or $Node.SelectNodes('*').Count -ne 0) {
        throw "Unexpected icon element: $Name."
    }
    foreach ($key in $Attributes) {
        if (-not $Node.HasAttribute($key)) { throw "Missing $Name attribute: $key." }
    }
}

function Get-IconBrush {
    param([string] $Color)
    if ($Color -cnotmatch '^#[0-9A-Fa-f]{6}$') { throw 'Expected an opaque icon color.' }
    return [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString($Color))
}

$settings = [Xml.XmlReaderSettings]::new()
$settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
$settings.MaxCharactersInDocument = 8192
$reader = [Xml.XmlReader]::Create((Get-Item -LiteralPath $Source).FullName, $settings)
$svg = [Xml.XmlDocument]::new()
try { $svg.Load($reader) } finally { $reader.Dispose() }
$root = $svg.DocumentElement
$parts = $root.SelectNodes('*')
if ($root.Name -cne 'svg' -or $root.NamespaceURI -cne 'http://www.w3.org/2000/svg' -or
    $root.GetAttribute('viewBox') -cne '0 0 256 256' -or $root.GetAttribute('width') -cne '256' -or
    $root.GetAttribute('height') -cne '256' -or $parts.Count -ne 5 -or
    @($root.Attributes | Where-Object Name -CNotIn 'xmlns','width','height','viewBox','role','aria-labelledby').Count) {
    throw 'Unexpected application icon canvas.'
}
Assert-IconElement $parts[0] 'title' @('id')
Assert-IconElement $parts[1] 'desc' @('id')
$tile = $parts[2]
Assert-IconElement $tile 'rect' @('width', 'height', 'rx', 'fill')
if ($tile.width -cne '256' -or $tile.height -cne '256' -or $tile.rx -cne '24') { throw 'Unexpected icon tile.' }
$visual = [Windows.Media.DrawingVisual]::new()
$context = $visual.RenderOpen()
try {
    $context.DrawRoundedRectangle((Get-IconBrush $tile.fill), $null, [Windows.Rect]::new(0, 0, 256, 256), 24, 24)
    foreach ($path in $parts[3], $parts[4]) {
        Assert-IconElement $path 'path' @('fill', 'd')
        if ($path.d -cnotmatch '^M[0-9 AHLMV]+Z$') { throw 'Unexpected icon geometry.' }
        $geometry = [Windows.Media.Geometry]::Parse($path.d)
        if ($geometry.Bounds.IsEmpty -or -not ([Windows.Rect]::new(0, 0, 256, 256)).Contains($geometry.Bounds)) {
            throw 'Icon geometry outside canvas.'
        }
        $context.DrawGeometry((Get-IconBrush $path.fill), $null, $geometry)
    }
} finally { $context.Close() }

function ConvertTo-IconPng {
    param([int] $Size)
    $scale = $Size / 256.0
    $visual.Transform = [Windows.Media.ScaleTransform]::new($scale, $scale)
    $image = [Windows.Media.Imaging.RenderTargetBitmap]::new($Size, $Size, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
    $image.Render($visual)
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($image))
    $stream = [IO.MemoryStream]::new()
    try {
        $encoder.Save($stream)
        return ,$stream.ToArray()
    } finally { $stream.Dispose() }
}

$out = [IO.Directory]::CreateDirectory($OutputDirectory).FullName
foreach ($size in 44, 50, 150) {
    $file = if ($size -eq 50) { 'StoreLogo.png' } else { "Square$($size)x$($size)Logo.png" }
    [IO.File]::WriteAllBytes((Join-Path $out $file), (ConvertTo-IconPng $size))
}

# ICONDIR, followed by one 16-byte ICONDIRENTRY per PNG. Zero denotes 256.
$sizes = @(16, 20, 24, 32, 40, 48, 64, 96, 128, 256)
$frames = [Collections.Generic.List[byte[]]]::new()
$stream = [IO.MemoryStream]::new()
$writer = [IO.BinaryWriter]::new($stream)
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Count)
    $offset = 6 + 16 * $sizes.Count
    foreach ($size in $sizes) {
        $png = ConvertTo-IconPng $size
        $frames.Add($png)
        $writer.Write([byte]($size % 256))
        $writer.Write([byte]($size % 256))
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([int]$png.Length)
        $writer.Write([int]$offset)
        $offset += $png.Length
    }
    foreach ($frame in $frames) { $writer.Write($frame) }
    $writer.Flush()
    [IO.File]::WriteAllBytes((Join-Path $out 'NeNeCommander.ico'), $stream.ToArray())
} finally { $writer.Dispose() }
