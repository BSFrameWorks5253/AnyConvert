using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → EPUB.</summary>
public sealed class Fb2ToEpubLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to EPUB";
}
