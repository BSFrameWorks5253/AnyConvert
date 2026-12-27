using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → CUR.</summary>
public sealed class JxlToCurLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to CUR";
}
