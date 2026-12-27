using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → Minecraft world template.</summary>
public sealed class GmaToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to Minecraft world template";
}
