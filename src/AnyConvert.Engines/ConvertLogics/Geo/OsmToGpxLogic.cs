using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for OpenStreetMap → GPX.</summary>
public sealed class OsmToGpxLogic : ConversionPairLogicBase
{
    public override string From => "osm";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "OpenStreetMap to GPX";
}
