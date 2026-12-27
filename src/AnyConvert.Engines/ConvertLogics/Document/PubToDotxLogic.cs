using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → DOTX.</summary>
public sealed class PubToDotxLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to DOTX";
}
