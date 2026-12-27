using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → Sun Raster.</summary>
public sealed class QoiToRasLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to Sun Raster";
}
