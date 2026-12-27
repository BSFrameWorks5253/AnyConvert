using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → HTML.</summary>
public sealed class TexToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to HTML";
}
