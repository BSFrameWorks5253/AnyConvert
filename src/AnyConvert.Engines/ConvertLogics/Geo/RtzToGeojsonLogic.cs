using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for RTZ → GeoJSON.</summary>
public sealed class RtzToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "rtz";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "RTZ to GeoJSON";
}
