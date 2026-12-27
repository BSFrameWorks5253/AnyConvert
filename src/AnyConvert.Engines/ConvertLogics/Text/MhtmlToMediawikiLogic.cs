using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → MediaWiki.</summary>
public sealed class MhtmlToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to MediaWiki";
}
