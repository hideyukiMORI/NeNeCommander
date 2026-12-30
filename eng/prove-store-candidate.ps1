[CmdletBinding()]
param([Parameter(Mandatory)] [string] $OutputDirectory)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'store-candidate.ps1')

function Assert-CandidateRejection {
    param([scriptblock] $Action, [string] $Message)
    try { & $Action | Out-Null }
    catch {
        if (-not $_.Exception.Message.StartsWith($Message, [StringComparison]::Ordinal)) { throw }
        Write-Host "Rejected: $Message"
        return
    }
    throw "Missing rejection: $Message"
}

if ($OutputDirectory -notmatch '^[a-zA-Z]:[\\/]' -or (Test-Path -LiteralPath $OutputDirectory)) {
    throw 'Use a new absolute proof directory on a local test drive.'
}
$dir = (New-Item -ItemType Directory -Path $OutputDirectory).FullName
$identity = Join-Path $dir 'identity.json'
$id = [ordered]@{
    Name = 'Example.Candidate'
    Publisher = 'CN=00000000-0000-0000-0000-000000000000'
    PublisherDisplayName = 'Example & Co'
    DisplayName = 'A & B'
}
$id | ConvertTo-Json | Set-Content -LiteralPath $identity -Encoding utf8
foreach ($size in 44, 50, 150) {
    $file = if ($size -eq 50) { 'StoreLogo.png' } else { "Square${size}x${size}Logo.png" }
    $bitmap = [Drawing.Bitmap]::new($size, $size)
    try { $bitmap.Save((Join-Path $dir $file), [Drawing.Imaging.ImageFormat]::Png) }
    finally { $bitmap.Dispose() }
}
$commit = 'a' * 40
$review = [ordered]@{
    sourceCommit = $commit
    approvedVersion = '1.0.10'
    highestPrevious = '1.0.9.0'
    packageFamilyName = 'Example.Candidate_0000000000000'
}
function Write-FixtureReview {
    foreach ($file in 'identity.json','StoreLogo.png','Square44x44Logo.png','Square150x150Logo.png') {
        $review[$file] = (Get-FileHash -LiteralPath (Join-Path $dir $file)).Hash
    }
    $record = Join-Path $dir 'approval.json'
    $review | ConvertTo-Json | Set-Content -LiteralPath $record -Encoding utf8
    return (Get-FileHash -LiteralPath $record).Hash
}
function Read-FixtureInputs {
    $digest = Write-FixtureReview
    return Read-StoreCandidateInputs $dir '1.0.10' $commit $digest
}
foreach ($version in '0.1.0-beta.6','0.1.0','1.00.1','1.2','1.2.3.4','1.2.x',"1.2.3`n") {
    Assert-CandidateRejection { Get-StorePackageVersion $version 'verified-first' } 'Store requires'
}
foreach ($version in '65536.0.0','1.65536.1','1.0.65536') {
    Assert-CandidateRejection { Get-StorePackageVersion $version 'verified-first' } 'App version outside'
}
foreach ($history in '', 'unknown','1.0.9','1.0.9.65536','0.0.0.0') {
    Assert-CandidateRejection { Get-StorePackageVersion '1.0.10' $history } 'Store history'
}
foreach ($history in '1.0.10.0','1.0.10.1','1.1.0.0') {
    Assert-CandidateRejection { Get-StorePackageVersion '1.0.10' $history } 'The Store candidate must increase'
}
if ((Get-StorePackageVersion '65535.65535.65535' 'verified-first') -cne '65535.65535.65535.0') { throw 'First package.' }
$sample = [Text.Encoding]::UTF8.GetBytes('{"sourceCommit":"a","sourceCommit":"b"}')
Assert-CandidateRejection { Read-StoreRecord $sample @('sourceCommit') } 'Unexpected Store record field'
Assert-CandidateRejection { Read-StoreRecord ([Text.Encoding]::UTF8.GetBytes('{}')) @('highestPrevious') } 'Incomplete Store record'
$digest = Write-FixtureReview
Assert-CandidateRejection { Read-StoreCandidateInputs $dir '1.0.10' $commit ('0' * 64) } 'Store approval digest'
Assert-CandidateRejection { Read-StoreCandidateInputs $dir '1.0.10' ('b' * 40) $digest } 'Unapproved Store source'
Assert-CandidateRejection { Read-StoreCandidateInputs $dir '1.0.11' $commit $digest } 'Unapproved Store source'
$inputData = Read-FixtureInputs
if ($inputData.version -cne '1.0.10.0') { throw 'Numeric version ordering.' }
if ($inputData.identity.DisplayName -cne $id.DisplayName) { throw 'Identity changed.' }
Assert-CandidateRejection { Read-StoreCandidateInputs '.' } 'Store candidate inputs require'
foreach ($field in $id.Keys) {
    $id | ConvertTo-Json | Set-Content -LiteralPath $identity -Encoding utf8
    $digest = Write-FixtureReview
    $bad = @{} + $id
    $bad[$field] = if ($field -in 'Name', 'Publisher') { 'bad/value' } else { " $($id[$field])" }
    $bad | ConvertTo-Json | Set-Content -LiteralPath $identity -Encoding utf8
    Assert-CandidateRejection { Read-StoreCandidateInputs $dir '1.0.10' $commit $digest } 'Store input differs from approval'
    $message = if ($field -in 'Name', 'Publisher') { 'Expected a package name' } else { 'Invalid Store identity field' }
    Assert-CandidateRejection { Read-FixtureInputs } $message
}
$json = $id | ConvertTo-Json -Compress
$json.Replace('{', '{"Name":"Other",') | Set-Content -LiteralPath $identity -Encoding utf8
Assert-CandidateRejection { Read-FixtureInputs } 'Unexpected Store record field'
$json | Set-Content -LiteralPath $identity -Encoding utf8
$logo = Join-Path $dir 'StoreLogo.png'
[IO.File]::WriteAllBytes($logo, $inputData.inputs['Square44x44Logo.png'])
Assert-CandidateRejection { Read-FixtureInputs } 'Invalid PNG header or dimensions'
[IO.File]::WriteAllText($logo, 'not an image')
Assert-CandidateRejection { Read-FixtureInputs } 'Invalid PNG header or dimensions'
[IO.File]::WriteAllBytes($logo, $inputData.inputs['StoreLogo.png'])
$inputData = Read-FixtureInputs
$payload = (New-Item -ItemType Directory -Path (Join-Path $dir 'Fixture')).FullName
$binary = Join-Path $payload 'NeNeCommander.App.exe'
[IO.File]::WriteAllText($binary, 'inert packaging fixture')
$expected = @{ 'NeNeCommander.App.exe' = (Get-FileHash -LiteralPath $binary).Hash }
Assert-StoreCandidateContents $payload $expected
Assert-CandidateRejection { Assert-StoreCandidateContents $payload @{} } 'Unexpected or changed'
Assert-CandidateRejection { Assert-StoreCandidateContents $payload @{ 'NeNeCommander.App.exe' = 'changed' } } 'Unexpected or changed'
$expected['missing'] = 'missing'
Assert-CandidateRejection { Assert-StoreCandidateContents $payload $expected } 'Missing package entry'
[IO.File]::WriteAllText((Join-Path $payload 'README.txt'), 'ZIP only')
$files = @(foreach ($file in Get-ChildItem $payload -File) {
    @{ path = $file.Name; sha256 = (Get-FileHash -LiteralPath $file.FullName).Hash }
})
$zip = Join-Path $dir 'Fixture.zip'
[IO.Compression.ZipFile]::CreateFromDirectory($payload, $zip, [IO.Compression.CompressionLevel]::Optimal, $true)
Assert-CandidateRejection { Assert-StoreArchive $zip 'Fixture' @() } 'Unexpected ZIP entry'
Assert-CandidateRejection { Assert-StoreArchive $zip 'Fixture' (@($files) + @{path='missing';sha256='bad'}) } 'Missing ZIP entry'
$changed = @($files | ForEach-Object { @{ path = $_.path; sha256 = 'bad' } })
Assert-CandidateRejection { Assert-StoreArchive $zip 'Fixture' $changed } 'Changed ZIP entry'
[IO.File]::WriteAllText($logo, 'changed')
Assert-CandidateRejection { New-StoreCandidatePackage $inputData $dir $payload $files 'Fixture' $dir } 'Published artwork differs'
[IO.File]::WriteAllBytes($logo, $inputData.inputs['StoreLogo.png'])
$other = (New-Item -ItemType Directory -Path (Join-Path $dir 'wrong-family')).FullName
Copy-Item -LiteralPath $zip -Destination $other
Assert-CandidateRejection { New-StoreCandidatePackage $inputData $other $payload $files 'Fixture' $dir } 'SDK package family mismatch'
if (Test-Path -LiteralPath (Join-Path $other 'Fixture.msix')) { throw 'Unverified family published.' }
$review.packageFamilyName = 'Example.Candidate_m8z88z54g2w36'
$inputData = Read-FixtureInputs
$result = New-StoreCandidatePackage $inputData $dir $payload $files 'Fixture' $dir
if ($result.checkedFiles -ne 5 -or $result.packageVersion -cne '1.0.10.0' -or
    $result.sha256 -ne (Get-FileHash -LiteralPath (Join-Path $dir 'Fixture.msix')).Hash) { throw 'Incorrect candidate evidence.' }
Assert-CandidateRejection { New-StoreCandidatePackage $inputData $dir $payload $files 'Fixture' $dir } 'Store candidate output already exists'
$evidence = $result | ConvertTo-Json -Depth 12 | ConvertFrom-Json -AsHashtable
if ($evidence.approvedInputs.sourceCommit -cne $commit -or $evidence.identity.Name -cne $id.Name -or
    $evidence.inventory.Count -ne 5 -or $evidence.inventory.Contains('README.txt')) { throw 'Lost candidate metadata.' }
$unpacked = (Get-ChildItem "$dir/store-candidate/unpacked" -Directory).FullName
[xml] $xml = Get-Content (Join-Path $unpacked 'AppxManifest.xml') -Raw
$app = $xml.Package.Applications.Application
if ($xml.Package.Identity.Version -cne $result.packageVersion -or $xml.Package.Identity.ProcessorArchitecture -cne 'x64' -or
    $xml.Package.Identity.Name -cne $id.Name -or $xml.Package.Identity.Publisher -cne $id.Publisher -or
    $xml.Package.Properties.DisplayName -cne $id.DisplayName -or $app.VisualElements.DisplayName -cne $id.DisplayName -or
    $xml.Package.Properties.PublisherDisplayName -cne $id.PublisherDisplayName -or
    $app.TrustLevel -cne 'mediumIL' -or $app.RuntimeBehavior -cne 'packagedClassicApp' -or
    $xml.Package.Capabilities.ChildNodes.Count -ne 1 -or $xml.Package.Capabilities.Capability.Name -cne 'runFullTrust') {
    throw 'Incorrect manifest.'
}
Write-Host 'Store candidate fixture passed.'
