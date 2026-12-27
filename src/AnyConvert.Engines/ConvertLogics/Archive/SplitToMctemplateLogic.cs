using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → Minecraft world template.</summary>
public sealed class SplitToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to Minecraft world template";
}
