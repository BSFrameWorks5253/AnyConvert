using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → JPEG XL.</summary>
public sealed class PdnToJxlLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to JPEG XL";
}
