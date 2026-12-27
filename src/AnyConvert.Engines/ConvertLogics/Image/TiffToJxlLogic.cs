using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → JPEG XL.</summary>
public sealed class TiffToJxlLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to JPEG XL";
}
