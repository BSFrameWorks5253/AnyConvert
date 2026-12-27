using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → TSV.</summary>
public sealed class FodsToTsvLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to TSV";
}
