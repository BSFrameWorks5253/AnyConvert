using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → ODS.</summary>
public sealed class XltToOdsLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to ODS";
}
