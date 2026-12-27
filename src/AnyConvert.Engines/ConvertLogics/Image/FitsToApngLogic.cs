using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → APNG.</summary>
public sealed class FitsToApngLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to APNG";
}
