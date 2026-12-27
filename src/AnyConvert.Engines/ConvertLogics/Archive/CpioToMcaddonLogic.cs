using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → Minecraft add-on.</summary>
public sealed class CpioToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to Minecraft add-on";
}
