using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KML → GeoJSON.</summary>
public sealed class KmlToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "kml";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KML to GeoJSON";
}
