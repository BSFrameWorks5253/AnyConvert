using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → reStructuredText.</summary>
public sealed class TexToRstLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to reStructuredText";
}
