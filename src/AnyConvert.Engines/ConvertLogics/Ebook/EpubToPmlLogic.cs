using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → PML.</summary>
public sealed class EpubToPmlLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to PML";
}
