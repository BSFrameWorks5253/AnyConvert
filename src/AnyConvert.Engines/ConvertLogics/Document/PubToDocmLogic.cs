using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → DOCM.</summary>
public sealed class PubToDocmLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to DOCM";
}
