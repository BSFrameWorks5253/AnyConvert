using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → LaTeX.</summary>
public sealed class TypToTexLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to LaTeX";
}
