using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → Typst.</summary>
public sealed class OpmlToTypLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to Typst";
}
