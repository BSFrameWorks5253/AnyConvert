using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → CSV.</summary>
public sealed class SdcToCsvLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to CSV";
}
