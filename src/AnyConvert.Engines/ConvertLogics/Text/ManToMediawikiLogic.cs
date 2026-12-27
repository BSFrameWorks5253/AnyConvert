using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → MediaWiki.</summary>
public sealed class ManToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to MediaWiki";
}
