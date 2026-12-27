using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → EPUB.</summary>
public sealed class OebToEpubLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to EPUB";
}
