using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Garmin FIT → Shapefile.</summary>
public sealed class FitToShpLogic : ConversionPairLogicBase
{
    public override string From => "fit";
    public override string To => "shp";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Garmin FIT to Shapefile";
}
