using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for OpenStreetMap → GeoJSON.</summary>
public sealed class OsmToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "osm";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "OpenStreetMap to GeoJSON";
}
