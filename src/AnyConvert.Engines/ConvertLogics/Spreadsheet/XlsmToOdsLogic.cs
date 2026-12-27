using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → ODS.</summary>
public sealed class XlsmToOdsLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to ODS";
}
