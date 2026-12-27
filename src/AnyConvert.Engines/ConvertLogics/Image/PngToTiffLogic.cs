using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → TIFF.</summary>
public sealed class PngToTiffLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to TIFF";
}
