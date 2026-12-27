using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → Minecraft pack.</summary>
public sealed class MctemplateToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to Minecraft pack";
}
