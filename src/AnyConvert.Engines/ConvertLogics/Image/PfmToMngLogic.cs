using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → MNG.</summary>
public sealed class PfmToMngLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to MNG";
}
