using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → XLTX.</summary>
public sealed class NumbersToXltxLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to XLTX";
}
