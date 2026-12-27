using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → Typst.</summary>
public sealed class AdocToTypLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to Typst";
}
