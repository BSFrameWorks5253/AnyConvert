using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → Sun Raster.</summary>
public sealed class ApngToRasLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to Sun Raster";
}
