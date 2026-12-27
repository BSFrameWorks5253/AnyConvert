using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → DocBook.</summary>
public sealed class MediawikiToDbkLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to DocBook";
}
