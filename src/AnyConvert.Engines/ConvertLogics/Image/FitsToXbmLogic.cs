using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → XBM.</summary>
public sealed class FitsToXbmLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to XBM";
}
