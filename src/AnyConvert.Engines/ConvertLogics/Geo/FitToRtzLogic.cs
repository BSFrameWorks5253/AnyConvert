using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Garmin FIT → RTZ.</summary>
public sealed class FitToRtzLogic : ConversionPairLogicBase
{
    public override string From => "fit";
    public override string To => "rtz";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Garmin FIT to RTZ";
}
