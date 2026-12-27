using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → JPEG XL.</summary>
public sealed class GifToJxlLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to JPEG XL";
}
