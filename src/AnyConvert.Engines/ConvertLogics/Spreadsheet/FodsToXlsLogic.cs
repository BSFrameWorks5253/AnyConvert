using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → XLS.</summary>
public sealed class FodsToXlsLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to XLS";
}
