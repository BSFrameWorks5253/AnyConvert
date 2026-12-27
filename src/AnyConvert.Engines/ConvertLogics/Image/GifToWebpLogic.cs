using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → WEBP.</summary>
public sealed class GifToWebpLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to WEBP";
}
