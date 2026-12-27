using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → ICO.</summary>
public sealed class WebpToIcoLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to ICO";
}
