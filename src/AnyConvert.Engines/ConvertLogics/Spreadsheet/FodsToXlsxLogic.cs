using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → XLSX.</summary>
public sealed class FodsToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to XLSX";
}
