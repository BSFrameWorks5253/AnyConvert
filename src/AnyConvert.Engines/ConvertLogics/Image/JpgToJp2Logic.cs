using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → JPEG 2000.</summary>
public sealed class JpgToJp2Logic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to JPEG 2000";
}
