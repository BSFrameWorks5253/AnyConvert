using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoJSON → RTZ.</summary>
public sealed class GeojsonToRtzLogic : ConversionPairLogicBase
{
    public override string From => "geojson";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoJSON to RTZ";
}
