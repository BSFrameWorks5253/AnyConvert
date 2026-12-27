using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → XLT.</summary>
public sealed class EtToXltLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to XLT";
}
