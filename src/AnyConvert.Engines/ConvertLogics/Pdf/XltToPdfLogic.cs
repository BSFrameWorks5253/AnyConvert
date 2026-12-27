using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XLT → PDF.</summary>
public sealed class XltToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XLT to PDF";
}
