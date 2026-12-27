using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → AVIF.</summary>
public sealed class PfmToAvifLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to AVIF";
}
