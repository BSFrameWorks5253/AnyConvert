using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → TIFF.</summary>
public sealed class JxlToTiffLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to TIFF";
}
