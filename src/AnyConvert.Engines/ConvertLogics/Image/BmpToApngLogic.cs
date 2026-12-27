using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → APNG.</summary>
public sealed class BmpToApngLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to APNG";
}
