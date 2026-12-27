using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → XLT.</summary>
public sealed class NumbersToXltLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to XLT";
}
