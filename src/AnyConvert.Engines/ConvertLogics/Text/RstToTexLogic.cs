using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → LaTeX.</summary>
public sealed class RstToTexLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to LaTeX";
}
