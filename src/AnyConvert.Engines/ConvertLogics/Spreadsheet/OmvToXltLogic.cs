using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → XLT.</summary>
public sealed class OmvToXltLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to XLT";
}
