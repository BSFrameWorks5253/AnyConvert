using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for FODS → OTS.</summary>
public sealed class FodsToOtsLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "FODS to OTS";
}
