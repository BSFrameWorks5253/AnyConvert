using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → XLSM.</summary>
public sealed class SdcToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to XLSM";
}
