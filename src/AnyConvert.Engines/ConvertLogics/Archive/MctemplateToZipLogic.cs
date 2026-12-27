using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → ZIP.</summary>
public sealed class MctemplateToZipLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to ZIP";
}
