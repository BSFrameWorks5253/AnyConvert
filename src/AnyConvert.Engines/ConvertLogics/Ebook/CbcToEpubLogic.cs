using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → EPUB.</summary>
public sealed class CbcToEpubLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to EPUB";
}
