using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → CUR.</summary>
public sealed class CalToCurLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to CUR";
}
