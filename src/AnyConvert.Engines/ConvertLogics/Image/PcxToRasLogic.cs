using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → Sun Raster.</summary>
public sealed class PcxToRasLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to Sun Raster";
}
