using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → XLTX.</summary>
public sealed class EtToXltxLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to XLTX";
}
