using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → Textile.</summary>
public sealed class OpmlToTextileLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to Textile";
}
