using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoJSON → KMZ.</summary>
public sealed class GeojsonToKmzLogic : ConversionPairLogicBase
{
    public override string From => "geojson";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoJSON to KMZ";
}
