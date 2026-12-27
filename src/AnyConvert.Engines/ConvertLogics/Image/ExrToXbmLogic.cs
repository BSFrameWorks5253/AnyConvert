using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → XBM.</summary>
public sealed class ExrToXbmLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to XBM";
}
