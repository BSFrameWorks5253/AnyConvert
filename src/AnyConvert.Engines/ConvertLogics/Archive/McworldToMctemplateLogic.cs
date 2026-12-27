using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → Minecraft world template.</summary>
public sealed class McworldToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to Minecraft world template";
}
