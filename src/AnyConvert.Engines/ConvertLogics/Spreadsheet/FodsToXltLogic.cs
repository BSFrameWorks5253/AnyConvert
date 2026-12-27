using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → XLT.</summary>
public sealed class FodsToXltLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to XLT";
}
