using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → EPUB.</summary>
public sealed class AzwToEpubLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to EPUB";
}
