using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → XPM.</summary>
public sealed class WebpToXpmLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to XPM";
}
