using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → LaTeX.</summary>
public sealed class HtmlToTexLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to LaTeX";
}
