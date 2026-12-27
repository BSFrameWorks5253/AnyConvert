using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for OpenStreetMap → Shapefile.</summary>
public sealed class OsmToShpLogic : ConversionPairLogicBase
{
    public override string From => "osm";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "OpenStreetMap to Shapefile";
}
