using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → TIFF.</summary>
public sealed class AvifToTiffLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to TIFF";
}
