using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → CSV.</summary>
public sealed class EtToCsvLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to CSV";
}
