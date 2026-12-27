using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Shapefile → KML.</summary>
public sealed class ShpToKmlLogic : ConversionPairLogicBase
{
    public override string From => "shp";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Shapefile to KML";
}
