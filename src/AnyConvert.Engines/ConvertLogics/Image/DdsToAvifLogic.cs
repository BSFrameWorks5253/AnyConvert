using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → AVIF.</summary>
public sealed class DdsToAvifLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to AVIF";
}
