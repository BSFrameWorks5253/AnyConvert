using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → XLTX.</summary>
public sealed class TsvToXltxLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to XLTX";
}
