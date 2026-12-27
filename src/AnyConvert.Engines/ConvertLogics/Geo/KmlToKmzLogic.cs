using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KML → KMZ.</summary>
public sealed class KmlToKmzLogic : ConversionPairLogicBase
{
    public override string From => "kml";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KML to KMZ";
}
