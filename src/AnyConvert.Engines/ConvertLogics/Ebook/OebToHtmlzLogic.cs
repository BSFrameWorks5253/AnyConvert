using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → HTMLZ.</summary>
public sealed class OebToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to HTMLZ";
}
