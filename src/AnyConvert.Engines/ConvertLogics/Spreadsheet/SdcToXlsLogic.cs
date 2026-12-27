using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → XLS.</summary>
public sealed class SdcToXlsLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to XLS";
}
