using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → XLTX.</summary>
public sealed class OmvToXltxLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to XLTX";
}
