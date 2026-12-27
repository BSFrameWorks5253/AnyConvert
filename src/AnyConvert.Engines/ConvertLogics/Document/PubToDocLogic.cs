using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → DOC.</summary>
public sealed class PubToDocLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to DOC";
}
