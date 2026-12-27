using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → XLT.</summary>
public sealed class OdsToXltLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to XLT";
}
