using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → JPEG 2000.</summary>
public sealed class PngToJp2Logic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to JPEG 2000";
}
