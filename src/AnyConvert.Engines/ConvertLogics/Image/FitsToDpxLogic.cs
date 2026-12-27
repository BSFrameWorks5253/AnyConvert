using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → DPX.</summary>
public sealed class FitsToDpxLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to DPX";
}
