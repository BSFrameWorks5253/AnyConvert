using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → MediaWiki.</summary>
public sealed class MdToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to MediaWiki";
}
