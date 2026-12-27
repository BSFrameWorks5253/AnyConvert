using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → OTS.</summary>
public sealed class NumbersToOtsLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to OTS";
}
