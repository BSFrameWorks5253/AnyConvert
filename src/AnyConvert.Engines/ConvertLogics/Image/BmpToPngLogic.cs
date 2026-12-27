using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → PNG.</summary>
public sealed class BmpToPngLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to PNG";
}
