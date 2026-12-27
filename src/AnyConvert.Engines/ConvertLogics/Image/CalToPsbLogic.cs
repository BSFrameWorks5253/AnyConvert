using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → PSB.</summary>
public sealed class CalToPsbLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to PSB";
}
