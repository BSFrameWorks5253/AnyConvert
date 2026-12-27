using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → AVIF.</summary>
public sealed class PpmToAvifLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to AVIF";
}
