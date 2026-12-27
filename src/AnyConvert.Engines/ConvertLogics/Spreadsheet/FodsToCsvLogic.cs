using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → CSV.</summary>
public sealed class FodsToCsvLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to CSV";
}
