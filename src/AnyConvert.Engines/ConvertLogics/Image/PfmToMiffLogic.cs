using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → MIFF.</summary>
public sealed class PfmToMiffLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to MIFF";
}
