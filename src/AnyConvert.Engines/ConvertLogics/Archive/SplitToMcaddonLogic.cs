using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → Minecraft add-on.</summary>
public sealed class SplitToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to Minecraft add-on";
}
