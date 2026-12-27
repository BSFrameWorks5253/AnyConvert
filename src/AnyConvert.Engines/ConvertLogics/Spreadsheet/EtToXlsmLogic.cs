using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → XLSM.</summary>
public sealed class EtToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to XLSM";
}
