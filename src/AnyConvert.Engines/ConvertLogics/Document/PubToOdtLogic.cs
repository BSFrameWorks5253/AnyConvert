using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → ODT.</summary>
public sealed class PubToOdtLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to ODT";
}
