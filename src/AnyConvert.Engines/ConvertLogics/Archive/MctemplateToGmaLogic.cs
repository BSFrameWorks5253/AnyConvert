using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → Garry's Mod addon (GMA).</summary>
public sealed class MctemplateToGmaLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to Garry's Mod addon (GMA)";
}
