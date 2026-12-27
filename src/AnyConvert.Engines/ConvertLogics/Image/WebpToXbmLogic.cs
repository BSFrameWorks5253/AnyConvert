using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → XBM.</summary>
public sealed class WebpToXbmLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to XBM";
}
