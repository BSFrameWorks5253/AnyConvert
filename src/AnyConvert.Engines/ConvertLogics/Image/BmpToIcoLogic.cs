using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → ICO.</summary>
public sealed class BmpToIcoLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to ICO";
}
