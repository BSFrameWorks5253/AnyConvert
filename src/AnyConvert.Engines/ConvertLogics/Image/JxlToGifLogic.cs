using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → GIF.</summary>
public sealed class JxlToGifLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to GIF";
}
