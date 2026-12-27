using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for OpenStreetMap → KML.</summary>
public sealed class OsmToKmlLogic : ConversionPairLogicBase
{
    public override string From => "osm";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "OpenStreetMap to KML";
}
