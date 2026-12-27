using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → ICNS.</summary>
public sealed class BmpToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to ICNS";
}
