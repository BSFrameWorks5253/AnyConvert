using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → AVIF.</summary>
public sealed class FitsToAvifLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to AVIF";
}
