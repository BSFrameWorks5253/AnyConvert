using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → Markdown.</summary>
public sealed class TexToMdLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to Markdown";
}
