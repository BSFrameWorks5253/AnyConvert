using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → EPUB.</summary>
public sealed class CbtToEpubLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to EPUB";
}
