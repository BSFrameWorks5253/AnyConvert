using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → XLTX.</summary>
public sealed class OtsToXltxLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to XLTX";
}
