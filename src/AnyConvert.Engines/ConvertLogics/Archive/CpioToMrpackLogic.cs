using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → Modrinth modpack.</summary>
public sealed class CpioToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to Modrinth modpack";
}
