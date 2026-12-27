using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → Man page.</summary>
public sealed class TexToManLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to Man page";
}
