using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XLS → PDF.</summary>
public sealed class XlsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XLS to PDF";
}
