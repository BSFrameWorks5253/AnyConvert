using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → XBM.</summary>
public sealed class JxrToXbmLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to XBM";
}
