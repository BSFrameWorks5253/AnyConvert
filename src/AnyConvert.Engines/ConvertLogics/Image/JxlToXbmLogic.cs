using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → XBM.</summary>
public sealed class JxlToXbmLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to XBM";
}
