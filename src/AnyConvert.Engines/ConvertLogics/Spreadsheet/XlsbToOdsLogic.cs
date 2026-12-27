using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → ODS.</summary>
public sealed class XlsbToOdsLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to ODS";
}
