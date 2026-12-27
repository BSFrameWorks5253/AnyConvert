using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → SNB.</summary>
public sealed class EpubToSnbLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to SNB";
}
