using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → MOBI.</summary>
public sealed class HtmlzToMobiLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to MOBI";
}
