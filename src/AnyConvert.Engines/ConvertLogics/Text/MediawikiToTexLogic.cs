using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → LaTeX.</summary>
public sealed class MediawikiToTexLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to LaTeX";
}
