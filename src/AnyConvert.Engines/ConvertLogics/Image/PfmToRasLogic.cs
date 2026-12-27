using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → Sun Raster.</summary>
public sealed class PfmToRasLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to Sun Raster";
}
