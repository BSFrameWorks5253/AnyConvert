using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → XLT.</summary>
public sealed class TsvToXltLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to XLT";
}
