using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Garmin FIT → GPX.</summary>
public sealed class FitToGpxLogic : ConversionPairLogicBase
{
    public override string From => "fit";
    public override string To => "gpx";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Garmin FIT to GPX";
}
