using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → SGI.</summary>
public sealed class WebpToSgiLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to SGI";
}
