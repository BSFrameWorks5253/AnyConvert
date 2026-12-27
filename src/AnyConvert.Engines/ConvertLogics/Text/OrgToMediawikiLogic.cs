using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → MediaWiki.</summary>
public sealed class OrgToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to MediaWiki";
}
