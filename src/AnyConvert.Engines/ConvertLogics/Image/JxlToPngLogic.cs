using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PNG.</summary>
public sealed class JxlToPngLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PNG";
}
