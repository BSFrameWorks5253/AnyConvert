using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for GPX → KMZ.</summary>
public sealed class GpxToKmzLogic : ConversionPairLogicBase
{
    public override string From => "gpx";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "GPX to KMZ";
}
