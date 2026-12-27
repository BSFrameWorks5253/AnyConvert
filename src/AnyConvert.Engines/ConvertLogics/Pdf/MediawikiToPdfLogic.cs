using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MediaWiki → PDF.</summary>
public sealed class MediawikiToPdfLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MediaWiki to PDF";
}
