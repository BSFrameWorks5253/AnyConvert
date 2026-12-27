using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → XBM.</summary>
public sealed class BmpToXbmLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to XBM";
}
