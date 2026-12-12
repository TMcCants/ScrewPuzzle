param(
    [ValidateSet('Check','Upload','Status')][string]$Action = 'Check',
    [string]$KeyPath = 'C:\Users\Sweet\.codex\credentials\unscrew-wonders-ios\AuthKey_45C8G63R5U.p8',
    [string]$IpaPath,
    [string]$Version,
    [string]$BuildNumber,
    [string]$UploadId
)
$ErrorActionPreference = 'Stop'
$appId = '6846231729'
function ConvertTo-Base64Url([byte[]]$Bytes) {
    [Convert]::ToBase64String($Bytes).TrimEnd('=').Replace('+','-').Replace('/','_')
}
function Invoke-Apple([string]$Method, [string]$Path, $Body) {
    $now = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
    $header = ConvertTo-Base64Url ([Text.Encoding]::UTF8.GetBytes('{"alg":"ES256","kid":"45C8G63R5U","typ":"JWT"}'))
    $claims = @{iss='333854fc-c2d1-408b-a8c7-9aa4812959e0';iat=$now;exp=($now+600);aud='appstoreconnect-v1'} | ConvertTo-Json -Compress
    $payload = ConvertTo-Base64Url ([Text.Encoding]::UTF8.GetBytes($claims))
    $signer = [Security.Cryptography.ECDsa]::Create()
    try {
        $signer.ImportFromPem([IO.File]::ReadAllText($KeyPath))
        $sig = $signer.SignData([Text.Encoding]::UTF8.GetBytes("$header.$payload"), [Security.Cryptography.HashAlgorithmName]::SHA256, [Security.Cryptography.DSASignatureFormat]::IeeeP1363FixedFieldConcatenation)
    } finally { $signer.Dispose() }
    $args = @{Method=$Method;Uri="https://api.appstoreconnect.apple.com/v1/$Path";Headers=@{Authorization="Bearer $header.$payload.$(ConvertTo-Base64Url $sig)"};ContentType='application/json'}
    if($null -ne $Body) { $args.Body = $Body | ConvertTo-Json -Depth 20 -Compress }
    Invoke-RestMethod @args
}
if($Action -eq 'Check') {
    $app = Invoke-Apple GET "apps/$appId" $null
    [pscustomobject]@{Authenticated=$true;Name=$app.data.attributes.name;BundleId=$app.data.attributes.bundleId}
    return
}
if($Action -eq 'Status') {
    if(!$UploadId) { throw 'UploadId is required.' }
    (Invoke-Apple GET "buildUploads/$UploadId`?include=build" $null) | ConvertTo-Json -Depth 20
    return
}
if(!$IpaPath -or !$Version -or !$BuildNumber) { throw 'IpaPath, Version and BuildNumber are required.' }
$ipa = Get-Item -LiteralPath $IpaPath
if($ipa.Extension -ne '.ipa') { throw 'Expected a signed .ipa file.' }
$upload = Invoke-Apple POST 'buildUploads' @{data=@{type='buildUploads';attributes=@{cfBundleShortVersionString=$Version;cfBundleVersion=$BuildNumber;platform='IOS'};relationships=@{app=@{data=@{type='apps';id=$appId}}}}}
$id = $upload.data.id
Write-Output "Build upload ID: $id"
$file = Invoke-Apple POST 'buildUploadFiles' @{data=@{type='buildUploadFiles';attributes=@{fileName=$ipa.Name;fileSize=$ipa.Length;assetType='ASSET';uti='com.apple.ipa'};relationships=@{buildUpload=@{data=@{type='buildUploads';id=$id}}}}}
$stream = [IO.File]::OpenRead($ipa.FullName)
$client = [Net.Http.HttpClient]::new()
try {
    foreach($op in $file.data.attributes.uploadOperations) {
        $uri = [Uri]$op.url
        if($uri.Scheme -ne 'https' -or !($uri.Host.EndsWith('.apple.com') -or $uri.Host.EndsWith('.icloud.com'))) { throw 'Unexpected Apple upload host.' }
        $null = $stream.Seek([long]$op.offset,[IO.SeekOrigin]::Begin)
        $bytes = [byte[]]::new([int]$op.length)
        $stream.ReadExactly($bytes)
        $request = [Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::new($op.method),$uri)
        $request.Content = [Net.Http.ByteArrayContent]::new($bytes)
        foreach($h in $op.requestHeaders) {
            if(!$request.Headers.TryAddWithoutValidation($h.name,[string]$h.value)) { $null = $request.Content.Headers.TryAddWithoutValidation($h.name,[string]$h.value) }
        }
        try {
            $response = $client.Send($request)
            try { $null = $response.EnsureSuccessStatusCode() } finally { $response.Dispose() }
        } finally { $request.Dispose() }
        Write-Output "Uploaded bytes $($op.offset) through $([long]$op.offset + [long]$op.length)."
    }
} finally { $stream.Dispose(); $client.Dispose() }
$result = Invoke-Apple PATCH "buildUploadFiles/$($file.data.id)" @{data=@{type='buildUploadFiles';id=$file.data.id;attributes=@{uploaded=$true}}}
[pscustomobject]@{UploadId=$id;FileId=$file.data.id;DeliveryState=$result.data.attributes.assetDeliveryState} | ConvertTo-Json -Depth 10
