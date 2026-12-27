using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KMZ → KML.</summary>
public sealed class KmzToKmlLogic : ConversionPairLogicBase
{
    public override string From => "kmz";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KMZ to KML";
}
