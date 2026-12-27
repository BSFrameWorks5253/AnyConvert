using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → EML.</summary>
public sealed class PubToEmlLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to EML";
}
