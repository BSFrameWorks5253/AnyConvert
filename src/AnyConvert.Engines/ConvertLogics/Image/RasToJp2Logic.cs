using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → JPEG 2000.</summary>
public sealed class RasToJp2Logic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to JPEG 2000";
}
