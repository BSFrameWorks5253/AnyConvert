using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → AsciiDoc.</summary>
public sealed class TextileToAdocLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to AsciiDoc";
}
