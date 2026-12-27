using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → OPML.</summary>
public sealed class MediawikiToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to OPML";
}
