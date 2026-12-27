using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → APNG.</summary>
public sealed class PfmToApngLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to APNG";
}
