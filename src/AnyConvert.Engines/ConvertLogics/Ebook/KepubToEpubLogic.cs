using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → EPUB.</summary>
public sealed class KepubToEpubLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to EPUB";
}
