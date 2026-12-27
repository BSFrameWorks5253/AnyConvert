using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → XLSM.</summary>
public sealed class OdsToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to XLSM";
}
