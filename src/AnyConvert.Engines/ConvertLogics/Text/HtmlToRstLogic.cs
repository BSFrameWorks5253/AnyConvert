using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → reStructuredText.</summary>
public sealed class HtmlToRstLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to reStructuredText";
}
