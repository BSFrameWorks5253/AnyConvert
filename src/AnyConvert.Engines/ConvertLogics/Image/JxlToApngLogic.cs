using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → APNG.</summary>
public sealed class JxlToApngLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to APNG";
}
