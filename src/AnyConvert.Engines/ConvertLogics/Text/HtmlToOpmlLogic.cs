using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → OPML.</summary>
public sealed class HtmlToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to OPML";
}
