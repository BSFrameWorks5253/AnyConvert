using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PFM.</summary>
public sealed class FitsToPfmLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PFM";
}
