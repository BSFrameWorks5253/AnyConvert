using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → Minecraft pack.</summary>
public sealed class SplitToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to Minecraft pack";
}
