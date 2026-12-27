using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → XLS.</summary>
public sealed class XltToXlsLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to XLS";
}
