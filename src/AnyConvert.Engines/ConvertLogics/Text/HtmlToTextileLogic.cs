using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → Textile.</summary>
public sealed class HtmlToTextileLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to Textile";
}
