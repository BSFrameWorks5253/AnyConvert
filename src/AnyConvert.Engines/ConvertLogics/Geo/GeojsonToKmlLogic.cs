using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoJSON → KML.</summary>
public sealed class GeojsonToKmlLogic : ConversionPairLogicBase
{
    public override string From => "geojson";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoJSON to KML";
}
