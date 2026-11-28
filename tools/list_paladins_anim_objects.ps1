param(
    [string]$PackagePath = "C:\Personal\projects\DrogozSurvivor\tools\ueexplorer_output\unpacked\DROGOZ_ASSETS_SF.upk",
    [string]$OutputDirectory = "C:\Personal\projects\DrogozSurvivor\tools\paladins_animation_objects"
)

$ErrorActionPreference = "Continue"
$toolDir = "C:\Personal\projects\DrogozSurvivor\tools\ueexplorer162\extracted\ue-explorer"
[Reflection.Assembly]::LoadFrom($toolDir + "\Eliot.Utilities.dll") | Out-Null
[Reflection.Assembly]::LoadFrom($toolDir + "\Eliot.UELib.dll") | Out-Null
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null

$package = [UELib.UnrealLoader]::LoadPackage($PackagePath, [IO.FileAccess]::Read)
$package.InitializePackage([UELib.UnrealPackage+InitFlags]::All)
$lines = New-Object Collections.Generic.List[string]
try {
    foreach ($object in $package.Objects) {
        $type = $object.GetType().FullName
        $name = $object.Name
        if ($object.PackageIndex.Index -eq 1321 -or $object.PackageIndex.Index -ge 19730) {
            $table = $object.ExportTable
            $lines.Add("OBJECT|name=$([string]$object.Name)|type=$type|index=$($object.PackageIndex.Index)|offset=$($table.SerialOffset)|size=$($table.SerialSize)")
            if ($type -match "UAnimTree|UAnimSet|UAnimNode") {
                try {
                    $text = $object.Decompile()
                    $safe = ($name -replace "[^A-Za-z0-9_.-]", "_")
                    $path = Join-Path $OutputDirectory ($safe + ".txt")
                    [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding($false)))
                    $lines.Add("DECOMPILED|name=$name|path=$path|length=$($text.Length)")
                } catch {
                    $lines.Add("ERROR|name=$name|message=$($_.Exception.Message.Replace("`r", " ").Replace("`n", " "))")
                }
            }
        }
    }
    [IO.File]::WriteAllLines((Join-Path $OutputDirectory "manifest.txt"), $lines, (New-Object Text.UTF8Encoding($false)))
} finally {
    $package.Dispose()
}
Write-Output ("ANIM_OBJECTS " + $lines.Count)
