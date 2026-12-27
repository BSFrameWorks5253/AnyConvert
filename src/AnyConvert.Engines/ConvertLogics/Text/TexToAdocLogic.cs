using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → AsciiDoc.</summary>
public sealed class TexToAdocLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to AsciiDoc";
}
