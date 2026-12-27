using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoPackage → Shapefile.</summary>
public sealed class GpkgToShpLogic : ConversionPairLogicBase
{
    public override string From => "gpkg";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoPackage to Shapefile";
}
