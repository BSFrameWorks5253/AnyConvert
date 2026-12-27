using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → Minecraft world.</summary>
public sealed class CpioToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to Minecraft world";
}
