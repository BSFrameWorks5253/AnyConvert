using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → LaTeX.</summary>
public sealed class MdToTexLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to LaTeX";
}
