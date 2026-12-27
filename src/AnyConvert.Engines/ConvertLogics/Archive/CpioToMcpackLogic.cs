using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → Minecraft pack.</summary>
public sealed class CpioToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to Minecraft pack";
}
