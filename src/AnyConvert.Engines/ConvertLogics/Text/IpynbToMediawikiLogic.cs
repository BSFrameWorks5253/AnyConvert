using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → MediaWiki.</summary>
public sealed class IpynbToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to MediaWiki";
}
