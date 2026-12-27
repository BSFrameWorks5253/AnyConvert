using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MediaWiki → Jupyter.</summary>
public sealed class MediawikiToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "mediawiki";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MediaWiki to Jupyter";
}
