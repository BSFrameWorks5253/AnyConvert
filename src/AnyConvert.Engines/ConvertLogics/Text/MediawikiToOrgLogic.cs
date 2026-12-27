using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → Org.</summary>
public sealed class MediawikiToOrgLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to Org";
}
