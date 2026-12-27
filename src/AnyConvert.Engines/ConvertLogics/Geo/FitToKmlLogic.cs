using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Garmin FIT → KML.</summary>
public sealed class FitToKmlLogic : ConversionPairLogicBase
{
    public override string From => "fit";
    public override string To => "kml";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Garmin FIT to KML";
}
