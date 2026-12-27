using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → Man page.</summary>
public sealed class MediawikiToManLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to Man page";
}
