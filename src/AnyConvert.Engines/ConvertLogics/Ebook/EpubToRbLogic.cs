using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → RB.</summary>
public sealed class EpubToRbLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to RB";
}
