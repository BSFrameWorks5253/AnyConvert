using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → Typst.</summary>
public sealed class TexToTypLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to Typst";
}
