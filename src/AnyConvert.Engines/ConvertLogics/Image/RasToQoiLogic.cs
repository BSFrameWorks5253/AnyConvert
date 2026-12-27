using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → QOI.</summary>
public sealed class RasToQoiLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to QOI";
}
