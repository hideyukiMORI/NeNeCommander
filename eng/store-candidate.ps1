# Loaded by publish-release.ps1 and its offline fixture only. No signing or installation.
function Get-StorePackageVersion {
    param([string] $Version, [string] $History)
    if ($Version -cnotmatch '\A[1-9][0-9]{0,4}(\.(0|[1-9][0-9]{0,4})){2}\z') {
        throw 'Store requires a stable three-part App version.'
    }
    $candidate = [version] "$Version.0"
    if ([Math]::Max($candidate.Major, [Math]::Max($candidate.Minor, $candidate.Build)) -gt 65535) {
        throw 'App version outside Store range.'
    }
    if (-not [string]::Equals($History, 'verified-first', [StringComparison]::Ordinal)) {
        if ($History -cnotmatch '\A[1-9][0-9]{0,4}(\.(0|[1-9][0-9]{0,4})){3}\z' -or
            @($History.Split('.') | Where-Object { [int] $_ -gt 65535 }).Count) {
            throw 'Store history must be verified-first or the verified highest four-part package version.'
        }
        if ($candidate -le [version] $History) { throw 'The Store candidate must increase the package version.' }
    }
    return $candidate.ToString()
}

function Read-StoreRecord {
    param([byte[]] $Bytes, [string[]] $Keys)
    $json = [Text.UTF8Encoding]::new($false, $true).GetString($Bytes)
    $document = [Text.Json.JsonDocument]::Parse($json, [Text.Json.JsonDocumentOptions]::new())
    try {
        $record = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
        foreach ($property in $document.RootElement.EnumerateObject()) {
            if ([array]::IndexOf($Keys, $property.Name) -lt 0 -or $property.Value.ValueKind -ne 'String' -or
                -not $record.TryAdd($property.Name, $property.Value.GetString())) { throw 'Unexpected Store record field.' }
        }
        if ($record.Count -ne $Keys.Count) { throw 'Incomplete Store record.' }
        return $record
    } finally { $document.Dispose() }
}

function Get-StoreDigest {
    param([byte[]] $Bytes)
    return [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($Bytes)).ToLowerInvariant()
}

function Read-StoreCandidateInputs {
    param([string] $Directory, [string] $Version, [string] $Commit, [string] $ApprovalSha256)
    if (-not [IO.Path]::IsPathFullyQualified($Directory) -or $Directory -notmatch '^[A-Za-z]:[\\/]') {
        throw 'Store candidate inputs require an absolute local directory.'
    }
    $folder = Get-Item -LiteralPath $Directory -Force
    if (-not $folder.PSIsContainer -or [IO.DriveInfo]::new($folder.Root.Name).DriveType -ne 'Fixed') {
        throw 'Use a fixed local drive for candidate inputs.'
    }
    for ($parent = $folder; $null -ne $parent; $parent = $parent.Parent) {
        if ($parent.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Linked candidate input directory.' }
    }
    $sdk = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits/10/bin/10.0.26100.0/x64/makeappx.exe'
    if (-not (Test-Path -LiteralPath $sdk -PathType Leaf)) { throw 'Install the x64 packaging tools from Windows SDK 10.0.26100.0.' }
    $logos = [ordered]@{ 'StoreLogo.png' = 50; 'Square44x44Logo.png' = 44; 'Square150x150Logo.png' = 150 }
    $inputs = [ordered]@{}
    foreach ($name in @('approval.json', 'identity.json') + @($logos.Keys)) {
        $item = Get-Item -LiteralPath (Join-Path $folder.FullName $name) -Force
        if ($item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
            $item.Length -gt 1MB -or $item.Length -eq 0) { throw "Invalid Store candidate input: $name." }
        $inputs[$name] = [IO.File]::ReadAllBytes($item.FullName)
    }
    $approvalHash = Get-StoreDigest $inputs['approval.json']
    if ($ApprovalSha256 -notmatch '\A[0-9a-fA-F]{64}\z' -or $approvalHash -ne $ApprovalSha256) {
        throw 'Store approval digest differs from the reviewed record.'
    }
    $reviewed = @('identity.json') + @($logos.Keys)
    $approval = Read-StoreRecord $inputs['approval.json'] (@('sourceCommit','approvedVersion','highestPrevious','packageFamilyName') + $reviewed)
    if ($Commit -cnotmatch '\A[0-9a-f]{40}\z' -or -not $approval.sourceCommit.Equals($Commit, [StringComparison]::Ordinal) -or
        -not $approval.approvedVersion.Equals($Version, [StringComparison]::Ordinal)) {
        throw 'Unapproved Store source or version.'
    }
    $packageVersion = Get-StorePackageVersion $Version $approval.highestPrevious
    foreach ($file in $reviewed) {
        if ($approval[$file] -notmatch '\A[0-9a-fA-F]{64}\z' -or (Get-StoreDigest $inputs[$file]) -ne $approval[$file]) {
            throw "Store input differs from approval: $file."
        }
    }
    $id = Read-StoreRecord $inputs['identity.json'] @('Name','Publisher','PublisherDisplayName','DisplayName')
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
    if (-not $approval.packageFamilyName.StartsWith($id.Name + '_', [StringComparison]::Ordinal) -or
        $approval.packageFamilyName -cnotmatch '_[a-z0-9]{13}\z') { throw 'Invalid reviewed package family.' }
    return @{
        identity = $id; logos = $logos.Keys; inputs = $inputs; sdk = $sdk
        approval = $approval; approvalSha256 = $approvalHash; version = $packageVersion
    }
}

# Read the actual ZIP, including its extraction README, against the same inventory used for MSIX.
function Assert-StoreArchive {
    param([string] $Archive, [string] $Name, [array] $Files)
    $pending = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
    foreach ($file in $Files) { $pending.Add("$Name/$($file.path)", $file.sha256) }
    $zip = [IO.Compression.ZipFile]::OpenRead($Archive)
    try {
        foreach ($entry in $zip.Entries) {
            $path = $entry.FullName
            if (-not $pending.ContainsKey($path)) { throw "Unexpected ZIP entry: $path." }
            $stream = $entry.Open()
            try { $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream)) }
            finally { $stream.Dispose() }
            if ($hash -ne $pending[$path]) { throw "Changed ZIP entry: $path." }
            [void] $pending.Remove($path)
        }
        if ($pending.Count) { throw 'Missing ZIP entry.' }
    } finally { $zip.Dispose() }
}

function Assert-StoreCandidateContents {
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

function New-StoreCandidatePackage {
    param([hashtable] $Candidate, [string] $Destination, [string] $Payload, [array] $Files, [string] $Name, [string] $IconDirectory)
    $stage = Join-Path $Destination 'store-candidate'
    $package = Join-Path $Destination "$Name.msix"
    if ((Test-Path -LiteralPath $stage) -or (Test-Path -LiteralPath $package)) { throw 'Store candidate output already exists.' }
    Assert-StoreArchive (Join-Path $Destination "$Name.zip") $Name $Files
    foreach ($logo in $Candidate.logos) {
        if ((Get-FileHash -LiteralPath (Join-Path $IconDirectory $logo)).Hash -ne $Candidate.approval[$logo]) {
            throw "Published artwork differs from approval: $logo."
        }
    }
    $temporary = Join-Path $stage 'pending.msix'
    $assets = (New-Item -ItemType Directory -Path (Join-Path $stage 'Assets') -ErrorAction Stop).FullName
    $id = $Candidate.identity
    [xml] $manifest = @"
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
 xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
 xmlns:uap10="http://schemas.microsoft.com/appx/manifest/uap/windows10/10"
 xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"
 IgnorableNamespaces="uap uap10 rescap">
 <Identity Name="" Publisher="" Version="" ProcessorArchitecture="x64"/>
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
    $manifest.Package.Identity.SetAttribute('Version', $Candidate.version)
    $manifest.Package.Identity.SetAttribute('Name', $id.Name)
    $manifest.Package.Identity.SetAttribute('Publisher', $id.Publisher)
    $manifest.Package.Properties.DisplayName = $id.DisplayName
    $manifest.Package.Properties.PublisherDisplayName = $id.PublisherDisplayName
    $manifest.Package.Applications.Application.VisualElements.SetAttribute('DisplayName', $id.DisplayName)
    $manifest.Save((Join-Path $stage 'AppxManifest.xml'))
    $expected = [Collections.Specialized.OrderedDictionary]::new([StringComparer]::Ordinal)
    $mapping = [Collections.Generic.List[string]]::new()
    $mapping.Add('[Files]')
    foreach ($logo in $Candidate.logos) {
        [IO.File]::WriteAllBytes((Join-Path $assets $logo), $Candidate.inputs[$logo])
    }
    foreach ($path in @('AppxManifest.xml') + @($Candidate.logos | ForEach-Object { "Assets/$_" })) {
        $source = Join-Path $stage $path
        $hash = (Get-FileHash -LiteralPath $source).Hash
        if ($path.StartsWith('Assets/') -and $hash -ne $Candidate.approval[[IO.Path]::GetFileName($path)]) {
            throw 'Staged artwork differs from approval.'
        }
        $expected.Add($path, $hash)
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
    $pack = @('pack', '/no', '/f', $map, '/p', $temporary)
    $unpack = @('unpack', '/no', '/pfn', '/p', $temporary, '/d', $unpacked)
    & $Candidate.sdk @pack | Set-Content -LiteralPath (Join-Path $stage 'pack.log')
    if ($LASTEXITCODE -ne 0) { throw 'Store candidate pack failed.' }
    $packageHash = (Get-FileHash -LiteralPath $temporary).Hash.ToLowerInvariant()
    & $Candidate.sdk @unpack | Set-Content -LiteralPath (Join-Path $stage 'unpack.log')
    if ($LASTEXITCODE -ne 0) { throw 'Store candidate unpack failed.' }
    # /pfn names the directory with the SDK-derived full name, including publisher ID.
    $family = $Candidate.approval.packageFamilyName
    $publisherId = $family.Substring($id.Name.Length + 1)
    $fullName = "$($id.Name)_$($Candidate.version)_x64__$publisherId"
    $result = @(Get-ChildItem -LiteralPath $unpacked -Force)
    if ($result.Count -ne 1 -or -not $result[0].PSIsContainer -or
        ($result[0].Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        -not $result[0].Name.Equals($fullName, [StringComparison]::Ordinal)) { throw 'SDK package family mismatch.' }
    Assert-StoreCandidateContents -Directory $result[0].FullName -Expected $expected
    if ((Get-FileHash -LiteralPath $temporary).Hash -ne $packageHash) { throw 'Package changed during verification.' }
    [IO.File]::Move($temporary, $package)
    return [ordered]@{
        path = [IO.Path]::GetFileName($package)
        sha256 = $packageHash
        identity = $id
        packageVersion = $Candidate.version
        packageFamilyName = $family
        approvalSha256 = $Candidate.approvalSha256
        approvedInputs = $Candidate.approval
        inventory = $expected
        checkedFiles = $expected.Count
        manifestSha256 = $expected['AppxManifest.xml']
        tool = $Candidate.sdk
        pack = $pack
        unpack = $unpack
        status = 'unsigned candidate; installation, launch, certification and submission not performed'
    }
}
