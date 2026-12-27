using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → HTML.</summary>
public sealed class OpmlToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to HTML";
}
