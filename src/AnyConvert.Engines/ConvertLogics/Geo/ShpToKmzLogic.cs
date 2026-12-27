using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Shapefile → KMZ.</summary>
public sealed class ShpToKmzLogic : ConversionPairLogicBase
{
    public override string From => "shp";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Shapefile to KMZ";
}
