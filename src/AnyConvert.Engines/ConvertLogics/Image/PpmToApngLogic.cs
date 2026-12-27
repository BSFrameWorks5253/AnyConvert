using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → APNG.</summary>
public sealed class PpmToApngLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to APNG";
}
