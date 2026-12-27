using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → XLSM.</summary>
public sealed class OmvToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to XLSM";
}
