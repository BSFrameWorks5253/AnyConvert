using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → ICNS.</summary>
public sealed class PpmToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to ICNS";
}
