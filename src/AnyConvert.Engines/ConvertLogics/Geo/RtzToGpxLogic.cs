using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for RTZ → GPX.</summary>
public sealed class RtzToGpxLogic : ConversionPairLogicBase
{
    public override string From => "rtz";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "RTZ to GPX";
}
