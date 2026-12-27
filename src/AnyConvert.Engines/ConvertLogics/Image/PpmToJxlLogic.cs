using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → JPEG XL.</summary>
public sealed class PpmToJxlLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to JPEG XL";
}
