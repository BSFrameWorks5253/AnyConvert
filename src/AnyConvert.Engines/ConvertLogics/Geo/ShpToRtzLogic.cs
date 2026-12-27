using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Shapefile → RTZ.</summary>
public sealed class ShpToRtzLogic : ConversionPairLogicBase
{
    public override string From => "shp";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Shapefile to RTZ";
}
