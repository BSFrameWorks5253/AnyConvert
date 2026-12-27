using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → EPUB.</summary>
public sealed class MobiToEpubLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to EPUB";
}
