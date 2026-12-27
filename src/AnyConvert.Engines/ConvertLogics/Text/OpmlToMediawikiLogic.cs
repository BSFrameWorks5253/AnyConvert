using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → MediaWiki.</summary>
public sealed class OpmlToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to MediaWiki";
}
