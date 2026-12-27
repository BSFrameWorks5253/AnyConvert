using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoPackage → KMZ.</summary>
public sealed class GpkgToKmzLogic : ConversionPairLogicBase
{
    public override string From => "gpkg";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoPackage to KMZ";
}
