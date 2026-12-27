using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → TGA.</summary>
public sealed class WebpToTgaLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to TGA";
}
