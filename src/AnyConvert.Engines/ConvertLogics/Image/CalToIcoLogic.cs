using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → ICO.</summary>
public sealed class CalToIcoLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to ICO";
}
