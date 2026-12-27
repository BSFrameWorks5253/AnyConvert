using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → XLSX.</summary>
public sealed class EtToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to XLSX";
}
