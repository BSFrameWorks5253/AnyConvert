using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → PFM.</summary>
public sealed class PsbToPfmLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to PFM";
}
