using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → 7Z.</summary>
public sealed class MctemplateToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to 7Z";
}
