using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → OPML.</summary>
public sealed class DbkToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to OPML";
}
