using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → PPM.</summary>
public sealed class PfmToPpmLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to PPM";
}
