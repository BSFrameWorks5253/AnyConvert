using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → AsciiDoc.</summary>
public sealed class HtmlToAdocLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to AsciiDoc";
}
