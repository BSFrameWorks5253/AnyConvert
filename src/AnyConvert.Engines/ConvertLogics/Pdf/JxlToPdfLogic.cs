using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for JPEG XL → PDF.</summary>
public sealed class JxlToPdfLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "JPEG XL to PDF";
}
