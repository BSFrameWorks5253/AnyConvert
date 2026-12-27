using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → QOI.</summary>
public sealed class CalToQoiLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to QOI";
}
