using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for RTZ → Shapefile.</summary>
public sealed class RtzToShpLogic : ConversionPairLogicBase
{
    public override string From => "rtz";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "RTZ to Shapefile";
}
