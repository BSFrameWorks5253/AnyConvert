using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → OTS.</summary>
public sealed class OdsToOtsLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to OTS";
}
