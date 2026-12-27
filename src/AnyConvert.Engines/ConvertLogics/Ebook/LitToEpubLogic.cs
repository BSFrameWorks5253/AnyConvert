using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → EPUB.</summary>
public sealed class LitToEpubLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to EPUB";
}
