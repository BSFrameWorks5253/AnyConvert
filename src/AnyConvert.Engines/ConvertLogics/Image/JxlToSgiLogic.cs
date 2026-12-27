using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → SGI.</summary>
public sealed class JxlToSgiLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to SGI";
}
