using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → TSV.</summary>
public sealed class EtToTsvLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to TSV";
}
