using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → XLT.</summary>
public sealed class SdcToXltLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to XLT";
}
