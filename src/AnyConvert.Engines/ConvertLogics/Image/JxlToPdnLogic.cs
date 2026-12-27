using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → Paint.NET (PDN).</summary>
public sealed class JxlToPdnLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to Paint.NET (PDN)";
}
