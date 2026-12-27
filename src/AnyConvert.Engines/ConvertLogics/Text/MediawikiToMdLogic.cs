using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → Markdown.</summary>
public sealed class MediawikiToMdLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to Markdown";
}
