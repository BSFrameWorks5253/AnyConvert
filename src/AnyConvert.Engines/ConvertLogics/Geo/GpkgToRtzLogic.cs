using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GeoPackage → RTZ.</summary>
public sealed class GpkgToRtzLogic : ConversionPairLogicBase
{
    public override string From => "gpkg";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GeoPackage to RTZ";
}
