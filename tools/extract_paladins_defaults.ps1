param(
    [string]$PackagePath = "C:\Personal\projects\DrogozSurvivor\tools\ueexplorer_output\unpacked\TgGame.upk",
    [string]$OutputPath = "C:\Personal\projects\DrogozSurvivor\tools\paladins_default_objects.txt"
)

$ErrorActionPreference = "Continue"
$toolDir = "C:\Personal\projects\DrogozSurvivor\tools\ueexplorer162\extracted\ue-explorer"
[Reflection.Assembly]::LoadFrom($toolDir + "\Eliot.Utilities.dll") | Out-Null
[Reflection.Assembly]::LoadFrom($toolDir + "\Eliot.UELib.dll") | Out-Null

function Get-Sha256([byte[]]$Bytes) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        return ([BitConverter]::ToString($sha.ComputeHash($Bytes))).Replace("-", "").ToLowerInvariant()
    } finally {
        $sha.Dispose()
    }
}

function Get-ObjectBytes([int]$Offset, [int]$Size) {
    $stream = [IO.File]::OpenRead($PackagePath)
    try {
        $stream.Position = $Offset
        $bytes = New-Object byte[] $Size
        $read = 0
        while ($read -lt $Size) {
            $count = $stream.Read($bytes, $read, $Size - $read)
            if ($count -le 0) { throw "Short read at offset $Offset" }
            $read += $count
        }
        return ,$bytes
    } finally {
        $stream.Dispose()
    }
}

function Format-Scalar($Value) {
    if ($null -eq $Value) { return "<null>" }
    $text = [string]$Value
    return $text.Replace("`r", "\\r").Replace("`n", "\\n").Replace("`t", "\\t")
}

function Get-TableLabel($Index) {
    if ($null -eq $Index -or -not $Index) { return "none" }
    $table = $package.IndexToObjectResource($Index)
    if ($null -eq $table) { return "unresolved:$Index" }
    return "$($table.ClassName)'$($table.OuterName).$($table.ObjectName)'#$($table.Index)"
}

function Get-ClassChain([UELib.Core.UObject]$Object) {
    $names = New-Object Collections.Generic.List[string]
    $indexes = New-Object Collections.Generic.List[int]
    $current = $Object.ExportTable.ClassIndex
    $guard = 0
    while ($current -and $guard -lt 64) {
        $table = $package.IndexToObjectResource($current)
        if ($null -eq $table) { break }
        $names.Add([string]$table.ObjectName)
        $indexes.Add([int]$table.Index)
        if ($table -is [UELib.UImportTableItem]) { break }
        $current = $table.SuperIndex
        $guard++
    }
    return ,@($names.ToArray())
}

$packageBytes = [IO.File]::ReadAllBytes($PackagePath)
$packageHash = Get-Sha256 $packageBytes
$package = [UELib.UnrealLoader]::LoadPackage($PackagePath, [IO.FileAccess]::Read)
$package.InitializePackage([UELib.UnrealPackage+InitFlags]::All)

$patterns = @(
    "^Default__TgDevice_(Thrust|Salvo|Booster|DrogozInhand)$",
    "^Default__TgDeviceForm_(Thrust|Salvo|Booster)$",
    "^Default__TgDeviceFire_(Salvo|DrogozInhand|DrogozInhand_Salvo)$",
    "^Default__TgProj_(Loogie|DrogozRocket|Simulated)$",
    "^Default__TgProjectile$",
    "^Default__TgDevice_Charge$",
    "^Default__TgDamageType$",
    "^Default__TgDamageType_PaladinsExplosive$",
    "^Default__TgDamageType_PaladinsFire$",
    "^Default__TgDamageType_RangedBasicAttackImpulse$",
    "^Default__TgDamageType_GeneralImpulseOut$",
    "^Default__TgDamageType_GeneralMidImpulse$",
    "^Default__TgPawn$",
    "^Default__TgPawn_Character$",
    "^Default__TgPawn_Biped$",
    "^Default__TgObject$",
    "^Default__TgProperty$",
    "^Default__TgDevice$",
    "^Default__TgDeviceForm$",
    "^Default__TgDeviceFire$",
    "^Default__TgPawn_Drogoz$",
    "^Default__TgInventoryObject_Device$",
    "^Default__TgInventoryObject$",
    "^Default__TgEffectDamage$",
    "^Default__TgEffect$"
)

$writer = New-Object IO.StreamWriter($OutputPath, $false, (New-Object Text.UTF8Encoding($false)))
try {
    $writer.WriteLine("PACKAGE|$PackagePath")
    $writer.WriteLine("PACKAGE_SIZE|$($packageBytes.Length)")
    $writer.WriteLine("PACKAGE_SHA256|$packageHash")
    $writer.WriteLine("UE_VERSION|$($package.Version)")
    $writer.WriteLine("LICENSEE_VERSION|$($package.LicenseeVersion)")
    $writer.WriteLine("ENGINE_VERSION|$($package.EngineVersion)")
    $writer.WriteLine("COOKER_VERSION|$($package.CookerVersion)")
    $writer.WriteLine("PACKAGE_GUID|$($package.GUID)")
    $writer.WriteLine("EXPORT_COUNT|$($package.Exports.Count)")
    $writer.WriteLine("NAME_COUNT|$($package.Names.Count)")
    $writer.WriteLine("OBJECT_COUNT|$($package.Objects.Count)")

    $selected = @()
    foreach ($pattern in $patterns) {
        $selected += @($package.Objects | Where-Object { $_.Name -match $pattern -and $_.ExportTable -ne $null })
    }
    $selected = @($selected | Sort-Object { $_.PackageIndex.Index } -Unique)

    $classIndexes = New-Object Collections.Generic.HashSet[int]
    foreach ($object in $selected) {
        $writer.WriteLine("")
        $writer.WriteLine("OBJECT|$($object.Name)|runtime_type=$($object.GetType().FullName)")
        $writer.WriteLine("OBJECT_INDEX|$($object.PackageIndex.Index)")
        $writer.WriteLine("OBJECT_PATH|$($object.GetPath())")
        $writer.WriteLine("OBJECT_CLASS|$(Get-TableLabel $object.ExportTable.ClassIndex)")
        $writer.WriteLine("OBJECT_ARCHETYPE|$(Get-TableLabel $object.ExportTable.ArchetypeIndex)")
        $writer.WriteLine("OBJECT_FLAGS|$($object.ObjectFlags)")
        $writer.WriteLine("OBJECT_SERIAL_OFFSET|$($object.ExportTable.SerialOffset)")
        $writer.WriteLine("OBJECT_SERIAL_SIZE|$($object.ExportTable.SerialSize)")
        $bytes = Get-ObjectBytes $object.ExportTable.SerialOffset $object.ExportTable.SerialSize
        $writer.WriteLine("OBJECT_SERIAL_SHA256|$(Get-Sha256 $bytes)")

        $chain = Get-ClassChain $object
        $writer.WriteLine("CLASS_CHAIN|$($chain -join " -> ")")
        foreach ($classIndex in $chain) {
            # The second value is not returned by this helper; indexes are collected below from export tables.
        }
        $classIndex = $object.ExportTable.ClassIndex
        $guard = 0
        while ($classIndex -and $guard -lt 64) {
            [void]$classIndexes.Add([int]$classIndex.Index)
            $table = $package.IndexToObjectResource($classIndex)
            if ($null -eq $table -or $table -is [UELib.UImportTableItem]) { break }
            $classIndex = $table.SuperIndex
            $guard++
        }

        try {
            $object.Load()
            $writer.WriteLine("DESERIALIZE_STATE|$($object.DeserializationState)")
            if ($null -ne $object.ThrownException) {
                $writer.WriteLine("DESERIALIZE_EXCEPTION|$(Format-Scalar $object.ThrownException)")
            }
            $writer.WriteLine("PROPERTY_COUNT|$($object.Properties.Count)")
            foreach ($property in $object.Properties) {
                $typeData = $property.PropertyTypeData
                $writer.WriteLine(
                    "PROPERTY|name=$($property.Name)|type=$($property.Type)|size=$($property.Size)|array_index=$($property.ArrayIndex)|struct=$($typeData.StructName)|enum=$($typeData.EnumName)|inner=$($typeData.InnerTypeName)|bool=$($property.BoolValue)|value=$(Format-Scalar $property.Value)"
                )
            }
        } catch {
            $writer.WriteLine("LOAD_EXCEPTION|$(Format-Scalar $_.Exception)")
        }
    }

    $writer.WriteLine("")
    $writer.WriteLine("CLASS_FIELDS_BEGIN")
    foreach ($export in $package.Exports) {
        if ($export.ClassName -notmatch "Property$") { continue }
        if (-not $classIndexes.Contains([int]$export.OuterIndex.Index)) { continue }
        $writer.WriteLine("CLASS_FIELD|class=$(Get-TableLabel $export.OuterIndex)|property=$($export.ObjectName)|type=$($export.ClassName)|index=$($export.Index)|offset=$($export.SerialOffset)|size=$($export.SerialSize)")
    }
    $writer.WriteLine("CLASS_FIELDS_END")
} finally {
    $writer.Dispose()
    $package.Dispose()
}
