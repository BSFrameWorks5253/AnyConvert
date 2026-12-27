using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → CSV.</summary>
public sealed class OtsToCsvLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to CSV";
}
