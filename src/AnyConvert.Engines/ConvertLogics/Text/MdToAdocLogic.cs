using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → AsciiDoc.</summary>
public sealed class MdToAdocLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to AsciiDoc";
}
