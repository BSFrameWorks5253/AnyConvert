using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → ODS.</summary>
public sealed class EtToOdsLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to ODS";
}
