using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → Minecraft world.</summary>
public sealed class MctemplateToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to Minecraft world";
}
