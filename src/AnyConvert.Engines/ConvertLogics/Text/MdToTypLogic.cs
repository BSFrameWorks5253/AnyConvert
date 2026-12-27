using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → Typst.</summary>
public sealed class MdToTypLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to Typst";
}
