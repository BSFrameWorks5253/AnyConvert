using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → Minecraft world template.</summary>
public sealed class McaddonToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to Minecraft world template";
}
