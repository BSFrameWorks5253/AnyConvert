using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → ODS.</summary>
public sealed class OmvToOdsLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to ODS";
}
