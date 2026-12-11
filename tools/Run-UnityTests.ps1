param(
    [string]$TestFilter = 'ScrewPuzzle.Tests.PlaneScrewGeometryTests;ScrewPuzzle.Tests.Radio3DInteractionTests;ScrewPuzzle.Tests.GumballTests',
    [string]$UnityPath,
    [string]$BuildTarget
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
if (!$UnityPath) {
    $versionLine = Get-Content (Join-Path $projectRoot 'ProjectSettings\ProjectVersion.txt') |
        Where-Object { $_ -match '^m_EditorVersion: ' }
    $version = ($versionLine -split ': ', 2)[1]
    $UnityPath = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Unity.exe"
}
if (!(Test-Path -LiteralPath $UnityPath)) { throw "Unity executable not found: $UnityPath" }

# Use a fresh snapshot: an open Editor holds an exclusive project lock, and tests
# must not share its Library or modify the player's progress through PlayerPrefs.
$runId = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
# Keep package paths below Windows' legacy path limit, including when the project
# itself is a worktree. Unity package importers do not all support long paths.
$snapshot = Join-Path $env:LOCALAPPDATA "UnscrewTests\$runId"
$output = Join-Path $projectRoot "Logs\UnityTests\$runId"
New-Item -ItemType Directory -Path $snapshot, $output -Force | Out-Null
foreach ($folder in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $projectRoot $folder) -Destination $snapshot -Recurse
}
$settingsPath = Join-Path $snapshot 'ProjectSettings\ProjectSettings.asset'
$settings = Get-Content -LiteralPath $settingsPath -Raw
$settings = $settings -replace '(?m)^  companyName: .*$', '  companyName: ScrewPuzzle Automated Tests'
$settings = $settings -replace '(?m)^  productName: .*$', "  productName: Unity Tests $runId"
Set-Content -LiteralPath $settingsPath -Value $settings -NoNewline

# The shipping workshop profile disables the older 2D levels. Legacy runtime
# tests load/restart those scenes by build index, so enable them in the copy.
$buildSettingsPath = Join-Path $snapshot 'ProjectSettings\EditorBuildSettings.asset'
$buildSettings = Get-Content -LiteralPath $buildSettingsPath -Raw
$buildSettings = $buildSettings -replace '(?m)^  - enabled: 0\r?$', '  - enabled: 1'
Set-Content -LiteralPath $buildSettingsPath -Value $buildSettings -NoNewline

$resultsPath = Join-Path $output 'results.xml'
$logPath = Join-Path $output 'Editor.log'
# Keep graphics enabled: these tests create RenderTextures and verify shaders.
# Quote native arguments explicitly because Start-Process joins ArgumentList.
$nativeArguments = @('-batchmode', '-job-worker-count', '4', '-projectPath', $snapshot,
    '-runTests', '-testPlatform', 'EditMode', '-testResults', $resultsPath, '-logFile', $logPath)
if ($TestFilter) { $nativeArguments += @('-testFilter', $TestFilter) }
if ($BuildTarget) { $nativeArguments += @('-buildTarget', $BuildTarget) }
$quotedArguments = foreach ($argument in $nativeArguments) {
    if ($argument.Contains('"')) { throw 'Arguments cannot contain double quotes.' }
    '"' + $argument + '"'
}
Write-Output "Running Unity tests in $snapshot"
Write-Output "Results and diagnostics: $output"
$process = Start-Process -FilePath $UnityPath -ArgumentList $quotedArguments -WindowStyle Hidden -PassThru `
    -RedirectStandardOutput (Join-Path $output 'stdout.log') `
    -RedirectStandardError (Join-Path $output 'stderr.log')
$process.WaitForExit()
if (!(Test-Path -LiteralPath $resultsPath)) {
    throw "Unity exited with code $($process.ExitCode) before writing results. Check $output (including stdout.log)."
}
[xml]$results = Get-Content -LiteralPath $resultsPath
$run = $results.'test-run'
Write-Output "Result: $($run.result); passed $($run.passed), failed $($run.failed), skipped $($run.skipped)."
if ($process.ExitCode -ne 0 -or $run.result -ne 'Passed') {
    throw "Unity tests did not pass. See $resultsPath"
}
