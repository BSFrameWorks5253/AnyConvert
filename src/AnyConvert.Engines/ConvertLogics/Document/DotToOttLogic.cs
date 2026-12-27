using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → OTT.</summary>
public sealed class DotToOttLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to OTT";
}
