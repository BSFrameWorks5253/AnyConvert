using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → DPX.</summary>
public sealed class JxlToDpxLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to DPX";
}
