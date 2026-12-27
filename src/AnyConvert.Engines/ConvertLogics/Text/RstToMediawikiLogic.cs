using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → MediaWiki.</summary>
public sealed class RstToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to MediaWiki";
}
