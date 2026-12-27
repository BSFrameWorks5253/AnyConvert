using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → LaTeX.</summary>
public sealed class TextileToTexLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to LaTeX";
}
