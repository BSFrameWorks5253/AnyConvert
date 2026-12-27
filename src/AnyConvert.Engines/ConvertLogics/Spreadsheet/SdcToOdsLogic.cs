using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → ODS.</summary>
public sealed class SdcToOdsLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to ODS";
}
