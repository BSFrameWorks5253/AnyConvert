using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for KMZ → RTZ.</summary>
public sealed class KmzToRtzLogic : ConversionPairLogicBase
{
    public override string From => "kmz";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "KMZ to RTZ";
}
