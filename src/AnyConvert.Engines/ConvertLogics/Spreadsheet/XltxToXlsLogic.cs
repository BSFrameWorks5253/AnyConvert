using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → XLS.</summary>
public sealed class XltxToXlsLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to XLS";
}
