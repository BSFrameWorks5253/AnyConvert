using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → XBM.</summary>
public sealed class TiffToXbmLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to XBM";
}
