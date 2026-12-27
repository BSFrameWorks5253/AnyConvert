using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → DOCX.</summary>
public sealed class PubToDocxLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to DOCX";
}
