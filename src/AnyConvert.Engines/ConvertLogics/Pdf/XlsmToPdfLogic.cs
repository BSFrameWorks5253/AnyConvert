using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XLSM → PDF.</summary>
public sealed class XlsmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XLSM to PDF";
}
