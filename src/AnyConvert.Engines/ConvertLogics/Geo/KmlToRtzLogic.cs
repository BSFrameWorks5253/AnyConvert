using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KML → RTZ.</summary>
public sealed class KmlToRtzLogic : ConversionPairLogicBase
{
    public override string From => "kml";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KML to RTZ";
}
