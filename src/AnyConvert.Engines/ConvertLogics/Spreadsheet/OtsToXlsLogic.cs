using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → XLS.</summary>
public sealed class OtsToXlsLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to XLS";
}
