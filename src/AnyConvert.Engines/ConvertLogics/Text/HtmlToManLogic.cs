using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → Man page.</summary>
public sealed class HtmlToManLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to Man page";
}
