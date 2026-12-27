using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → JPEG 2000.</summary>
public sealed class WebpToJp2Logic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to JPEG 2000";
}
