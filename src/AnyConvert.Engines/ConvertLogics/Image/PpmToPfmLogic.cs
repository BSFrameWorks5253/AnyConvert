using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → PFM.</summary>
public sealed class PpmToPfmLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to PFM";
}
