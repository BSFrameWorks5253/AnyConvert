using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → Textile.</summary>
public sealed class MediawikiToTextileLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to Textile";
}
