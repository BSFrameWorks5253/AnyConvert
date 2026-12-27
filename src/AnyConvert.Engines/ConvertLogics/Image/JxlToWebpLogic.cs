using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → WEBP.</summary>
public sealed class JxlToWebpLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to WEBP";
}
