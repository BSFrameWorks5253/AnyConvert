using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KML → GPX.</summary>
public sealed class KmlToGpxLogic : ConversionPairLogicBase
{
    public override string From => "kml";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KML to GPX";
}
