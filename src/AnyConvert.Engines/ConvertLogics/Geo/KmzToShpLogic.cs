using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KMZ → Shapefile.</summary>
public sealed class KmzToShpLogic : ConversionPairLogicBase
{
    public override string From => "kmz";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KMZ to Shapefile";
}
