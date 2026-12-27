using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → Minecraft world.</summary>
public sealed class SplitToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to Minecraft world";
}
