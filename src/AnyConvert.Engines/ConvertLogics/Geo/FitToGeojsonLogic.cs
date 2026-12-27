using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Geo;

/// <summary>Conversion logic script for Garmin FIT → GeoJSON.</summary>
public sealed class FitToGeojsonLogic : ConversionPairLogicBase
{
    public override string From => "fit";
    public override string To => "geojson";
    public override FormatCategory Category => FormatCategory.Geo;
    public override string DisplayName => "Garmin FIT to GeoJSON";
}
