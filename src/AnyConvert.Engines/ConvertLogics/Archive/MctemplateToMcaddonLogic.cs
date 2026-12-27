using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → Minecraft add-on.</summary>
public sealed class MctemplateToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to Minecraft add-on";
}
