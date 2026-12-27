using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → AVIF.</summary>
public sealed class JxlToAvifLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to AVIF";
}
