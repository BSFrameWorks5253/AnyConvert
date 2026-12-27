using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → HTML.</summary>
public sealed class MdToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to HTML";
}
