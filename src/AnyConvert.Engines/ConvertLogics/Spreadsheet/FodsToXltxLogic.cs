using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → XLTX.</summary>
public sealed class FodsToXltxLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to XLTX";
}
