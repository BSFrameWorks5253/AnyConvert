using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → JPEG 2000.</summary>
public sealed class CalToJp2Logic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to JPEG 2000";
}
