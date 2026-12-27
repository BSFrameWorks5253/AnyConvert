using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → MediaWiki.</summary>
public sealed class DbkToMediawikiLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "mediawiki";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to MediaWiki";
}
