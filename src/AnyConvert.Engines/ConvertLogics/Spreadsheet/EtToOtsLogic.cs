using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ET → OTS.</summary>
public sealed class EtToOtsLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ET to OTS";
}
