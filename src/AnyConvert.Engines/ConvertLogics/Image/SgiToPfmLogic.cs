using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → PFM.</summary>
public sealed class SgiToPfmLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to PFM";
}
