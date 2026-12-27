using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → DOTM.</summary>
public sealed class PubToDotmLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to DOTM";
}
