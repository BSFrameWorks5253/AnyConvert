using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoJSON → Shapefile.</summary>
public sealed class GeojsonToShpLogic : ConversionPairLogicBase
{
    public override string From => "geojson";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoJSON to Shapefile";
}
