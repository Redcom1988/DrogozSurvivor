param(
    [string]$PackagePath = "C:\Personal\projects\DrogozSurvivor\tools\ueexplorer_output\unpacked\TgGame.upk",
    [string]$OutputDirectory = "C:\Personal\projects\DrogozSurvivor\tools\paladins_classes"
)

$ErrorActionPreference = "Continue"
$toolDir = "C:\Personal\projects\DrogozSurvivor\tools\ueexplorer162\extracted\ue-explorer"
[Reflection.Assembly]::LoadFrom($toolDir + "\Eliot.Utilities.dll") | Out-Null
[Reflection.Assembly]::LoadFrom($toolDir + "\Eliot.UELib.dll") | Out-Null
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null

function Get-Sha256([byte[]]$Bytes) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        return ([BitConverter]::ToString($sha.ComputeHash($Bytes))).Replace("-", "").ToLowerInvariant()
    } finally {
        $sha.Dispose()
    }
}

$classNames = @(
    "TgDevice",
    "TgDevice_Charge",
    "TgDamageType",
    "TgDamageType_PaladinsExplosive",
    "TgDamageType_PaladinsFire",
    "TgDamageType_RangedBasicAttackImpulse",
    "TgDamageType_GeneralImpulseOut",
    "TgDamageType_GeneralMidImpulse",
    "TgPawn",
    "TgPawn_Character",
    "TgPawn_Biped",
    "TgObject",
    "TgProperty",
    "TgDevice_Thrust",
    "TgDevice_Salvo",
    "TgDevice_Booster",
    "TgDevice_DrogozInhand",
    "TgDeviceForm",
    "TgDeviceForm_Thrust",
    "TgDeviceForm_Salvo",
    "TgDeviceForm_Booster",
    "TgDeviceFire",
    "TgDeviceFire_DrogozInhand",
    "TgDeviceFire_DrogozInhand_Salvo",
    "TgDeviceFire_Salvo",
    "TgProjectile",
    "TgProj_Simulated",
    "TgProj_DrogozRocket",
    "TgProj_Loogie",
    "TgEffect",
    "TgEffectDamage",
    "TgPawn_Drogoz"
)

$package = [UELib.UnrealLoader]::LoadPackage($PackagePath, [IO.FileAccess]::Read)
$package.InitializePackage([UELib.UnrealPackage+InitFlags]::All)
$manifest = New-Object Collections.Generic.List[string]
try {
    foreach ($className in $classNames) {
        $class = $package.Objects | Where-Object { $_.Name -match ("^" + $className + "$") -and $_.GetType().FullName -eq "UELib.Core.UClass" } | Select-Object -First 1
        if ($null -eq $class) {
            $manifest.Add("MISSING|$className")
            continue
        }
        try {
            $text = $class.Decompile()
            $path = Join-Path $OutputDirectory ($className + ".uc.txt")
            [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding($false)))
            $table = $class.ExportTable
            $stream = [IO.File]::OpenRead($PackagePath)
            try {
                $stream.Position = $table.SerialOffset
                $bytes = New-Object byte[] $table.SerialSize
                $read = 0
                while ($read -lt $table.SerialSize) {
                    $count = $stream.Read($bytes, $read, $table.SerialSize - $read)
                    if ($count -le 0) { throw "Short read for $className" }
                    $read += $count
                }
            } finally {
                $stream.Dispose()
            }
            $manifest.Add("CLASS|$className|index=$($class.PackageIndex.Index)|offset=$($table.SerialOffset)|size=$($table.SerialSize)|sha256=$(Get-Sha256 $bytes)|decompile_length=$($text.Length)|path=$path")
        } catch {
            $manifest.Add("ERROR|$className|$($_.Exception.Message.Replace("`r", " ").Replace("`n", " "))")
        }
    }
    [IO.File]::WriteAllLines((Join-Path $OutputDirectory "manifest.txt"), $manifest, (New-Object Text.UTF8Encoding($false)))
} finally {
    $package.Dispose()
}
