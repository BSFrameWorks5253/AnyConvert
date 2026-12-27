using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → ODS.</summary>
public sealed class XlsToOdsLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to ODS";
}
