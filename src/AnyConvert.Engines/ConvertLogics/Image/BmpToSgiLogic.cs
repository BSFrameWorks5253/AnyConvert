using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → SGI.</summary>
public sealed class BmpToSgiLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to SGI";
}
