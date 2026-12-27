using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → MediaWiki.</summary>
public sealed class TexToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to MediaWiki";
}
