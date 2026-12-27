using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → CSV.</summary>
public sealed class OdsToCsvLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to CSV";
}
