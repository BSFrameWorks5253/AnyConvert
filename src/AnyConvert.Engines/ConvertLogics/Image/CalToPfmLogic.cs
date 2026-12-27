using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → PFM.</summary>
public sealed class CalToPfmLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to PFM";
}
