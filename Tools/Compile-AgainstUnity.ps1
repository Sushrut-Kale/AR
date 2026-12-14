param([string] $EditorData)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
if (!$EditorData) {
    $versionLine = Get-Content ProjectSettings/ProjectVersion.txt -TotalCount 1
    $version = $versionLine.Split(' ')[1]
    $EditorData = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Data"
}
$dotnet = Join-Path $EditorData 'NetCoreRuntime/dotnet.exe'
$csc = Join-Path $EditorData 'DotNetSdkRoslyn/csc.dll'
$output = New-Item 'Logs/MuseAR-compile' -ItemType Directory -Force
$utf8 = [Text.UTF8Encoding]::new($false)

function Compile-Assembly($Name, $Response, $SourceDir, $ExtraRefs) {
    if (!$Response) { throw "Missing a cached Unity compiler response file for $Name. Open this project in the matching Unity Editor first." }
    $options = [Collections.Generic.List[string]]::new()
    foreach ($line in Get-Content $Response.FullName) {
        if ($line.StartsWith('-define:')) { $options.Add($line) }
        if ($line.StartsWith('-r:')) {
            $path = $line.Substring(3).Trim('"')
            if ((Test-Path -LiteralPath $path) -and $path -notmatch 'MuseAR\.(Runtime|Editor|PlayModeTests)(\.ref)?\.dll$') {
                $options.Add($line)
            }
        }
    }
    foreach ($reference in $ExtraRefs) { $options.Add('-r:"' + $reference + '"') }
    $dll = Join-Path $output.FullName ($Name + '.dll')
    $options.Add('-out:"' + $dll + '"')
    $options.Add('-target:library')
    $options.Add('-langversion:9')
    $options.Add('-nologo')
    foreach ($source in Get-ChildItem $SourceDir -Filter '*.cs' -Recurse) { $options.Add('"' + $source.FullName + '"') }
    $rsp = Join-Path $output.FullName ($Name + '.rsp')
    [IO.File]::WriteAllLines($rsp, $options, $utf8)
    & $dotnet $csc "@$rsp"
    if ($LASTEXITCODE -ne 0) { throw "$Name compilation failed." }
    Write-Host "$Name compiled."
}

$files = Get-ChildItem 'Library/Bee/artifacts' -Recurse -Filter '*.rsp'
$player = $files | Where-Object { $_.Name -in 'Assembly-CSharp.rsp','MuseAR.Runtime.rsp' -and
    (Select-String -LiteralPath $_.FullName -SimpleMatch '-define:UNITY_ANDROID' -Quiet) -and
    !(Select-String -LiteralPath $_.FullName -Pattern '^-define:UNITY_EDITOR$' -Quiet) } | Select-Object -First 1
$editor = $files | Where-Object { $_.Name -in 'Assembly-CSharp-Editor.rsp','MuseAR.Editor.rsp' } | Select-Object -First 1
Compile-Assembly 'MuseAR.Android' $player 'Assets/MuseAR/Scripts' @()
Compile-Assembly 'MuseAR.Runtime' $editor 'Assets/MuseAR/Scripts' @()
$runtime = Join-Path $output.FullName 'MuseAR.Runtime.dll'
Compile-Assembly 'MuseAR.Editor' $editor 'Assets/MuseAR/Editor' @($runtime)
Compile-Assembly 'MuseAR.PlayModeTests' $editor 'Assets/MuseAR/Tests/PlayMode' @($runtime)
Compile-Assembly 'MuseAR.EditModeTests' $editor 'Assets/MuseAR/Tests/EditMode' @($runtime, (Join-Path $output.FullName 'MuseAR.Editor.dll'))

