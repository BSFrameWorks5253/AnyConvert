using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Shapefile → GeoJSON.</summary>
public sealed class ShpToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "shp";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Shapefile to GeoJSON";
}
