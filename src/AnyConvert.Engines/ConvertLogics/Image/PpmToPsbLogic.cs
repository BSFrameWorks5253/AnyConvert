using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → PSB.</summary>
public sealed class PpmToPsbLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to PSB";
}
