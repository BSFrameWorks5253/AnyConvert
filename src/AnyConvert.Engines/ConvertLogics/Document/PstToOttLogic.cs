using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → OTT.</summary>
public sealed class PstToOttLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to OTT";
}
