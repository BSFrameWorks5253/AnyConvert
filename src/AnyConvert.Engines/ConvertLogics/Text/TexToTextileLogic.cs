using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → Textile.</summary>
public sealed class TexToTextileLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to Textile";
}
