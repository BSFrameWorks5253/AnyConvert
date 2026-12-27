using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → JPEG XL.</summary>
public sealed class FitsToJxlLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to JPEG XL";
}
