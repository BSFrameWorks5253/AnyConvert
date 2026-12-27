using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → DocBook.</summary>
public sealed class OpmlToDbkLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to DocBook";
}
