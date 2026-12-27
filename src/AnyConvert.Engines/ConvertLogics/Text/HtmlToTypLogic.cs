using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → Typst.</summary>
public sealed class HtmlToTypLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to Typst";
}
