using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → AsciiDoc.</summary>
public sealed class TypToAdocLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to AsciiDoc";
}
