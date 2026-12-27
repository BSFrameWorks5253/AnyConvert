using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → ODS.</summary>
public sealed class NumbersToOdsLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to ODS";
}
