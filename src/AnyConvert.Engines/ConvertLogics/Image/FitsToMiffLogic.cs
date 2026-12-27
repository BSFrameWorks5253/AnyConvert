using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → MIFF.</summary>
public sealed class FitsToMiffLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to MIFF";
}
