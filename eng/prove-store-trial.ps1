[CmdletBinding()]
param([Parameter(Mandatory)] [string] $OutputDirectory)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'store-trial.ps1')

function Assert-TrialRejection {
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
    Name = 'Example.Trial'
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
$inputData = Read-StoreTrialInputs -Directory $dir
if ($inputData.identity.DisplayName -cne $id.DisplayName) { throw 'Identity changed.' }
Assert-TrialRejection { Read-StoreTrialInputs '.' } 'Store trial inputs require'
foreach ($field in $id.Keys) {
    $bad = @{} + $id
    $bad[$field] = if ($field -in 'Name', 'Publisher') { 'bad/value' } else { " $($id[$field])" }
    $bad | ConvertTo-Json | Set-Content -LiteralPath $identity -Encoding utf8
    $message = if ($field -in 'Name', 'Publisher') { 'Expected a package name' } else { 'Invalid Store identity field' }
    Assert-TrialRejection { Read-StoreTrialInputs $dir } $message
}
$json = $id | ConvertTo-Json -Compress
$json.Replace('{', '{"Name":"Other",') | Set-Content -LiteralPath $identity -Encoding utf8
Assert-TrialRejection { Read-StoreTrialInputs $dir } 'Expected four Store identity fields'
$json | Set-Content -LiteralPath $identity -Encoding utf8
$logo = Join-Path $dir 'StoreLogo.png'
[IO.File]::WriteAllBytes($logo, $inputData.inputs['Square44x44Logo.png'])
Assert-TrialRejection { Read-StoreTrialInputs $dir } 'Invalid PNG header or dimensions'
[IO.File]::WriteAllText($logo, 'not an image')
Assert-TrialRejection { Read-StoreTrialInputs $dir } 'Invalid PNG header or dimensions'
$payload = (New-Item -ItemType Directory -Path (Join-Path $dir 'payload')).FullName
$binary = Join-Path $payload 'NeNeCommander.App.exe'
[IO.File]::WriteAllText($binary, 'inert packaging fixture')
$expected = @{ 'NeNeCommander.App.exe' = (Get-FileHash -LiteralPath $binary).Hash }
Assert-StoreTrialContents $payload $expected
Assert-TrialRejection { Assert-StoreTrialContents $payload @{} } 'Unexpected or changed'
Assert-TrialRejection { Assert-StoreTrialContents $payload @{ 'NeNeCommander.App.exe' = 'changed' } } 'Unexpected or changed'
$expected['missing'] = 'missing'
Assert-TrialRejection { Assert-StoreTrialContents $payload $expected } 'Missing package entry'
$existing = Join-Path $dir 'Fixture-trial.msix'
[IO.File]::WriteAllText($existing, 'keep')
Assert-TrialRejection { New-StoreTrialPackage $inputData $dir $payload @() 'Fixture' } 'Store trial output already exists'
if ([IO.File]::ReadAllText($existing) -cne 'keep') { throw 'Existing package changed.' }
Write-Host 'Store trial fixture passed.'
