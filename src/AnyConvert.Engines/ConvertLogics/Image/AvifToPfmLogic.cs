using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PFM.</summary>
public sealed class AvifToPfmLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PFM";
}
