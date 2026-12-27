using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → XLS.</summary>
public sealed class OmvToXlsLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to XLS";
}
