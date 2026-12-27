using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for OpenStreetMap → KMZ.</summary>
public sealed class OsmToKmzLogic : ConversionPairLogicBase
{
    public override string From => "osm";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "OpenStreetMap to KMZ";
}
