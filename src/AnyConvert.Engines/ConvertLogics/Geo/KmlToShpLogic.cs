using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KML → Shapefile.</summary>
public sealed class KmlToShpLogic : ConversionPairLogicBase
{
    public override string From => "kml";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KML to Shapefile";
}
