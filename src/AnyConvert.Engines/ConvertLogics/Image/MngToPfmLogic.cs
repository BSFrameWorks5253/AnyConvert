using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → PFM.</summary>
public sealed class MngToPfmLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to PFM";
}
