using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → MediaWiki.</summary>
public sealed class TypToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to MediaWiki";
}
