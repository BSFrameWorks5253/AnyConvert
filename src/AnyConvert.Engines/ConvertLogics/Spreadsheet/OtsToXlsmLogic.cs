using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → XLSM.</summary>
public sealed class OtsToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to XLSM";
}
