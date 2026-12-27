using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → HEIC.</summary>
public sealed class CalToHeicLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to HEIC";
}
