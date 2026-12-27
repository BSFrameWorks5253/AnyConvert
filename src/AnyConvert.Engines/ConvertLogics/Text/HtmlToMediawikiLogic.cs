using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → MediaWiki.</summary>
public sealed class HtmlToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to MediaWiki";
}
