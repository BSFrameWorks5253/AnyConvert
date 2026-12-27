using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Garmin FIT → KMZ.</summary>
public sealed class FitToKmzLogic : ConversionPairLogicBase
{
    public override string From => "fit";
    public override string To => "kmz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Garmin FIT to KMZ";
}
