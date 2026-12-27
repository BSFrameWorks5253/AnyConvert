using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → AsciiDoc.</summary>
public sealed class MediawikiToAdocLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to AsciiDoc";
}
