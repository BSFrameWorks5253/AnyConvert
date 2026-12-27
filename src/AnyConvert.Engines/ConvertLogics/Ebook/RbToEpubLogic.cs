using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → EPUB.</summary>
public sealed class RbToEpubLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to EPUB";
}
