using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → EPUB.</summary>
public sealed class SnbToEpubLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to EPUB";
}
