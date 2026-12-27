using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → XPM.</summary>
public sealed class BmpToXpmLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to XPM";
}
