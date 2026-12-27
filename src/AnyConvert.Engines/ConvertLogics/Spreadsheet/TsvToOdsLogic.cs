using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → ODS.</summary>
public sealed class TsvToOdsLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to ODS";
}
