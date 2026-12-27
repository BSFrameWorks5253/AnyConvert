using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → CSV.</summary>
public sealed class OmvToCsvLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to CSV";
}
