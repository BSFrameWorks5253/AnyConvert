using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoPackage → GeoJSON.</summary>
public sealed class GpkgToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "gpkg";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoPackage to GeoJSON";
}
