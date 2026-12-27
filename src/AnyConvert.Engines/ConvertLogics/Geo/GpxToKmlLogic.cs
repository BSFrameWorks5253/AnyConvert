using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GPX → KML.</summary>
public sealed class GpxToKmlLogic : ConversionPairLogicBase
{
    public override string From => "gpx";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GPX to KML";
}
