# Loaded by publish-release.ps1 and its offline fixture only. No signing or installation.
function Read-StoreTrialInputs {
    param([string] $Directory)
    if (-not [IO.Path]::IsPathFullyQualified($Directory) -or $Directory -notmatch '^[A-Za-z]:[\\/]') {
        throw 'Store trial inputs require an absolute local directory.'
    }
    $folder = Get-Item -LiteralPath $Directory -Force
    if (-not $folder.PSIsContainer -or [IO.DriveInfo]::new($folder.Root.Name).DriveType -ne 'Fixed') {
        throw 'Use a fixed local drive for trial inputs.'
    }
    for ($parent = $folder; $null -ne $parent; $parent = $parent.Parent) {
        if ($parent.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Linked trial input directory.' }
    }
    $sdk = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits/10/bin/10.0.26100.0/x64/makeappx.exe'
    if (-not (Test-Path -LiteralPath $sdk -PathType Leaf)) { throw 'Install the x64 packaging tools from Windows SDK 10.0.26100.0.' }
    $logos = [ordered]@{ 'StoreLogo.png' = 50; 'Square44x44Logo.png' = 44; 'Square150x150Logo.png' = 150 }
    $inputs = [ordered]@{}
    foreach ($name in @('identity.json') + @($logos.Keys)) {
        $item = Get-Item -LiteralPath (Join-Path $folder.FullName $name) -Force
        if ($item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
            $item.Length -gt 1MB -or $item.Length -eq 0) { throw "Invalid Store trial input: $name." }
        $inputs[$name] = [IO.File]::ReadAllBytes($item.FullName)
    }
    $json = [Text.UTF8Encoding]::new($false, $true).GetString($inputs['identity.json'])
    $document = [Text.Json.JsonDocument]::Parse($json, [Text.Json.JsonDocumentOptions]::new())
    try {
        if ($document.RootElement.ValueKind -ne 'Object' -or @($document.RootElement.EnumerateObject()).Count -ne 4) {
            throw 'Expected four Store identity fields.'
        }
    } finally { $document.Dispose() }
    $id = $json | ConvertFrom-Json -AsHashtable
    if ($id -isnot [Collections.IDictionary] -or $id.Count -ne 4) { throw 'Expected four Store identity fields.' }
    foreach ($key in 'Name', 'Publisher', 'PublisherDisplayName', 'DisplayName') {
        $value = $id[$key]
        if ($value -isnot [string] -or ($value.Length -lt 1 -or $value.Length -gt 256) -or $value.Trim() -cne $value -or
            $value -match '[\p{Cc}]' -or $value.StartsWith('ms-resource:', [StringComparison]::OrdinalIgnoreCase)) {
            throw "Invalid Store identity field: $key."
        }
    }
    if ($id.Name -cnotmatch '^[a-zA-Z0-9.-]{3,50}$' -or
        $id.Publisher -cnotmatch '^CN=[0-9A-Fa-f]{8}(-[0-9A-Fa-f]{4}){3}-[0-9A-Fa-f]{12}$') {
        throw 'Expected a package name and Partner Center CN identifier.'
    }
    foreach ($name in $logos.Keys) {
        $bytes = $inputs[$name]
        $size = $logos[$name]
        if ($bytes.Length -lt 33 -or [Convert]::ToHexString($bytes, 0, 16) -cne '89504E470D0A1A0A0000000D49484452' -or
            [Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($bytes, 16)) -ne $size -or
            [Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($bytes, 20)) -ne $size) {
            throw "Invalid PNG header or dimensions: $name."
        }
        $stream = [IO.MemoryStream]::new($bytes, $false)
        try {
            $image = [Drawing.Image]::FromStream($stream, $false, $true)
            try {
                if ($image.RawFormat.Guid -ne [Drawing.Imaging.ImageFormat]::Png.Guid -or
                    $image.Width -ne $size -or $image.Height -ne $size) { throw "Invalid PNG: $name." }
            } finally { $image.Dispose() }
        } finally { $stream.Dispose() }
    }
    return @{ identity = $id; logos = $logos.Keys; inputs = $inputs; sdk = $sdk }
}

function Assert-StoreTrialContents {
    param([string] $Directory, [Collections.IDictionary] $Expected)
    $seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($item in Get-ChildItem -LiteralPath $Directory -Recurse -Force) {
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Linked package entry.' }
        if ($item.PSIsContainer) { continue }
        $relative = [IO.Path]::GetRelativePath($Directory, $item.FullName).Replace('\', '/')
        if ($relative -cin @('AppxBlockMap.xml', '[Content_Types].xml')) { continue }
        if (-not $Expected.Contains($relative) -or -not $seen.Add($relative) -or
            (Get-FileHash -LiteralPath $item.FullName).Hash -ne $Expected[$relative]) {
            throw "Unexpected or changed package entry: $relative."
        }
    }
    if ($seen.Count -ne $Expected.Count) { throw 'Missing package entry.' }
}

function New-StoreTrialPackage {
    param([hashtable] $Trial, [string] $Destination, [string] $Payload, [array] $Files, [string] $Name)
    $stage = Join-Path $Destination 'store-trial'
    $package = Join-Path $Destination "$Name-trial.msix"
    if ((Test-Path -LiteralPath $stage) -or (Test-Path -LiteralPath $package)) { throw 'Store trial output already exists.' }
    $assets = (New-Item -ItemType Directory -Path (Join-Path $stage 'Assets') -ErrorAction Stop).FullName
    $id = $Trial.identity
    [xml] $manifest = @"
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
 xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
 xmlns:uap10="http://schemas.microsoft.com/appx/manifest/uap/windows10/10"
 xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"
 IgnorableNamespaces="uap uap10 rescap">
 <Identity Name="" Publisher="" Version="1.0.0.0" ProcessorArchitecture="x64"/>
 <Properties><DisplayName/><PublisherDisplayName/><Logo>Assets\StoreLogo.png</Logo></Properties>
 <Dependencies><TargetDeviceFamily Name="Windows.Desktop" MinVersion="10.0.22000.0" MaxVersionTested="10.0.26100.0"/></Dependencies>
 <Resources><Resource Language="en-US"/><Resource Language="ja-JP"/><Resource Language="zh-CN"/></Resources>
 <Applications>
  <Application Id="App" Executable="NeNeCommander.App.exe" uap10:RuntimeBehavior="packagedClassicApp" uap10:TrustLevel="mediumIL">
   <uap:VisualElements DisplayName="" Description="Dual-pane file manager" BackgroundColor="transparent"
    Square44x44Logo="Assets\Square44x44Logo.png" Square150x150Logo="Assets\Square150x150Logo.png"/>
  </Application>
 </Applications>
 <Capabilities><rescap:Capability Name="runFullTrust"/></Capabilities>
</Package>
"@
    $manifest.Package.Identity.SetAttribute('Name', $id.Name)
    $manifest.Package.Identity.SetAttribute('Publisher', $id.Publisher)
    $manifest.Package.Properties.DisplayName = $id.DisplayName
    $manifest.Package.Properties.PublisherDisplayName = $id.PublisherDisplayName
    $manifest.Package.Applications.Application.VisualElements.SetAttribute('DisplayName', $id.DisplayName)
    $manifest.Save((Join-Path $stage 'AppxManifest.xml'))
    $expected = [ordered]@{}
    $mapping = [Collections.Generic.List[string]]::new()
    $mapping.Add('[Files]')
    foreach ($logo in $Trial.logos) {
        [IO.File]::WriteAllBytes((Join-Path $assets $logo), $Trial.inputs[$logo])
    }
    foreach ($path in @('AppxManifest.xml') + @($Trial.logos | ForEach-Object { "Assets/$_" })) {
        $source = Join-Path $stage $path
        $expected.Add($path, (Get-FileHash -LiteralPath $source).Hash)
        $mapping.Add(('"{0}" "{1}"' -f $source, $path.Replace('/', '\')))
    }
    foreach ($file in $Files) {
        if ($file.path -ceq 'README.txt') { continue } # ZIP extraction instructions
        $expected.Add($file.path, $file.sha256)
        $mapping.Add(('"{0}" "{1}"' -f (Join-Path $Payload $file.path), $file.path.Replace('/', '\')))
    }
    $map = Join-Path $stage 'mapping.txt'
    [IO.File]::WriteAllLines($map, $mapping, [Text.Encoding]::UTF8)
    $unpacked = Join-Path $stage 'unpacked'
    $pack = @('pack', '/no', '/f', $map, '/p', $package)
    $unpack = @('unpack', '/no', '/p', $package, '/d', $unpacked)
    & $Trial.sdk @pack | Set-Content -LiteralPath (Join-Path $stage 'pack.log')
    if ($LASTEXITCODE -ne 0) { throw 'Store trial pack failed.' }
    & $Trial.sdk @unpack | Set-Content -LiteralPath (Join-Path $stage 'unpack.log')
    if ($LASTEXITCODE -ne 0) { throw 'Store trial unpack failed.' }
    Assert-StoreTrialContents -Directory $unpacked -Expected $expected
    return [ordered]@{
        path = [IO.Path]::GetFileName($package)
        sha256 = (Get-FileHash -LiteralPath $package).Hash.ToLowerInvariant()
        identity = $id
        trialVersion = $manifest.Package.Identity.Version
        checkedFiles = $expected.Count
        manifestSha256 = $expected['AppxManifest.xml']
        tool = $Trial.sdk
        pack = $pack
        unpack = $unpack
        status = 'unsigned local trial only; installation, launch, certification and submission not performed'
    }
}
