using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → MediaWiki.</summary>
public sealed class TextileToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to MediaWiki";
}
