using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoPackage → GPX.</summary>
public sealed class GpkgToGpxLogic : ConversionPairLogicBase
{
    public override string From => "gpkg";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoPackage to GPX";
}
