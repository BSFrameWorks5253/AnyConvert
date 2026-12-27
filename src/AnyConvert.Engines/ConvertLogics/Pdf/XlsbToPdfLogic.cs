using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XLSB → PDF.</summary>
public sealed class XlsbToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XLSB to PDF";
}
