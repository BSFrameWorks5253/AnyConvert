using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → JPEG 2000.</summary>
public sealed class TiffToJp2Logic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to JPEG 2000";
}
