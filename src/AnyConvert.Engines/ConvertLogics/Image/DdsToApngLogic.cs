using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → APNG.</summary>
public sealed class DdsToApngLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to APNG";
}
