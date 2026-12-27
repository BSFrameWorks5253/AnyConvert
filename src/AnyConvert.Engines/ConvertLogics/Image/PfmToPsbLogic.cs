using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → PSB.</summary>
public sealed class PfmToPsbLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to PSB";
}
