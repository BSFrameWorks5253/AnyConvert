using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for RTZ → KML.</summary>
public sealed class RtzToKmlLogic : ConversionPairLogicBase
{
    public override string From => "rtz";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "RTZ to KML";
}
