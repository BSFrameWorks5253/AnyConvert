using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → ODS.</summary>
public sealed class OtsToOdsLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to ODS";
}
