using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → Minecraft add-on.</summary>
public sealed class ZxpToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to Minecraft add-on";
}
