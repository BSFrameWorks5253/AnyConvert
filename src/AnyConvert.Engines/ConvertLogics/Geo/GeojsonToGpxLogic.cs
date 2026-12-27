using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoJSON → GPX.</summary>
public sealed class GeojsonToGpxLogic : ConversionPairLogicBase
{
    public override string From => "geojson";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoJSON to GPX";
}
