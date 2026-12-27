using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → Modrinth modpack.</summary>
public sealed class MctemplateToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to Modrinth modpack";
}
