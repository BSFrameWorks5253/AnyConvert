using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → AVIF.</summary>
public sealed class TiffToAvifLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to AVIF";
}
