using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → XLSX.</summary>
public sealed class SdcToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to XLSX";
}
