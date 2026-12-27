using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → MediaWiki.</summary>
public sealed class AdocToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to MediaWiki";
}
