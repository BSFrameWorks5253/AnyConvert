using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → Typst.</summary>
public sealed class TextileToTypLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to Typst";
}
