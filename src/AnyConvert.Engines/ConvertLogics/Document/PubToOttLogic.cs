using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → OTT.</summary>
public sealed class PubToOttLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to OTT";
}
