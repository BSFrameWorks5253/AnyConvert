using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GPX → Shapefile.</summary>
public sealed class GpxToShpLogic : ConversionPairLogicBase
{
    public override string From => "gpx";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GPX to Shapefile";
}
