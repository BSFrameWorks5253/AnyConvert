using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → ODS.</summary>
public sealed class FodsToOdsLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to ODS";
}
