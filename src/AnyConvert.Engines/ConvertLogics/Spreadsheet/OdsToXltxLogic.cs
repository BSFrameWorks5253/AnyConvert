using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → XLTX.</summary>
public sealed class OdsToXltxLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to XLTX";
}
