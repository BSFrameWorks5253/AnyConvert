using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → JPEG 2000.</summary>
public sealed class BmpToJp2Logic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to JPEG 2000";
}
