using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → EPUB.</summary>
public sealed class PmlToEpubLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to EPUB";
}
