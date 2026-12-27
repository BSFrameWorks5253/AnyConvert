using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GPX → GeoJSON.</summary>
public sealed class GpxToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "gpx";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GPX to GeoJSON";
}
