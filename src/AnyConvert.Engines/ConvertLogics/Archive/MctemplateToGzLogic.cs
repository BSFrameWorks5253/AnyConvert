using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → GZ.</summary>
public sealed class MctemplateToGzLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to GZ";
}
