using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → EPUB.</summary>
public sealed class ChmToEpubLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to EPUB";
}
