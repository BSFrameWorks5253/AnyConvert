using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for OpenStreetMap → RTZ.</summary>
public sealed class OsmToRtzLogic : ConversionPairLogicBase
{
    public override string From => "osm";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "OpenStreetMap to RTZ";
}
