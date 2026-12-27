using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → XLT.</summary>
public sealed class OtsToXltLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to XLT";
}
