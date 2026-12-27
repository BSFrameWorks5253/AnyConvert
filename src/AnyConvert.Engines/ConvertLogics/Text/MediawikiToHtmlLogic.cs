using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → HTML.</summary>
public sealed class MediawikiToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to HTML";
}
