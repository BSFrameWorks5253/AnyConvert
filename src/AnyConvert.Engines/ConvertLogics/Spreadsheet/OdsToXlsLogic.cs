using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → XLS.</summary>
public sealed class OdsToXlsLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to XLS";
}
