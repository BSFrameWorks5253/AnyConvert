using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → reStructuredText.</summary>
public sealed class MediawikiToRstLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to reStructuredText";
}
