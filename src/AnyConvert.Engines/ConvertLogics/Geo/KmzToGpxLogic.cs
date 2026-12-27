using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KMZ → GPX.</summary>
public sealed class KmzToGpxLogic : ConversionPairLogicBase
{
    public override string From => "kmz";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KMZ to GPX";
}
