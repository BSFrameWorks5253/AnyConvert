using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → LaTeX.</summary>
public sealed class AdocToTexLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to LaTeX";
}
