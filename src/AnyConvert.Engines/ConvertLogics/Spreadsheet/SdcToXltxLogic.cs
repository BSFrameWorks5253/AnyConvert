using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → XLTX.</summary>
public sealed class SdcToXltxLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to XLTX";
}
