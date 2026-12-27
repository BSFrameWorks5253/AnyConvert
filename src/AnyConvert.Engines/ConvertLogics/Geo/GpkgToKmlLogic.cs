using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoPackage → KML.</summary>
public sealed class GpkgToKmlLogic : ConversionPairLogicBase
{
    public override string From => "gpkg";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoPackage to KML";
}
