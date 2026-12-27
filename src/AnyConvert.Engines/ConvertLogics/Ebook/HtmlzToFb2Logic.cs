using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → FB2.</summary>
public sealed class HtmlzToFb2Logic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to FB2";
}
