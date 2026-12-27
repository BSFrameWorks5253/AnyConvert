using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → XLSM.</summary>
public sealed class FodsToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to XLSM";
}
