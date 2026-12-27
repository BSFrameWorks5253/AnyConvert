using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → Markdown.</summary>
public sealed class HtmlToMdLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to Markdown";
}
