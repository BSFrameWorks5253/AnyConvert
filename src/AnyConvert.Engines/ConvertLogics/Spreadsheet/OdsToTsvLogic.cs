using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → TSV.</summary>
public sealed class OdsToTsvLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to TSV";
}
