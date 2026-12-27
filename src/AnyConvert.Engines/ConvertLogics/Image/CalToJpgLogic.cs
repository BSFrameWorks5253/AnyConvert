using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → JPG.</summary>
public sealed class CalToJpgLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to JPG";
}
