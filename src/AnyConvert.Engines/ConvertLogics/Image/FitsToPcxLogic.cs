using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PCX.</summary>
public sealed class FitsToPcxLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PCX";
}
