using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KMZ → GeoJSON.</summary>
public sealed class KmzToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "kmz";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KMZ to GeoJSON";
}
