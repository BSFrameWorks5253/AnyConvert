using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → PNG.</summary>
public sealed class CalToPngLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to PNG";
}
