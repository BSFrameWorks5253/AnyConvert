using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → Sun Raster.</summary>
public sealed class DpxToRasLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to Sun Raster";
}
