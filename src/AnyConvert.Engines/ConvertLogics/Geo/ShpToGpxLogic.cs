using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Shapefile → GPX.</summary>
public sealed class ShpToGpxLogic : ConversionPairLogicBase
{
    public override string From => "shp";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Shapefile to GPX";
}
