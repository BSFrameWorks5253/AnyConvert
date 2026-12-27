using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → Typst.</summary>
public sealed class MediawikiToTypLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to Typst";
}
