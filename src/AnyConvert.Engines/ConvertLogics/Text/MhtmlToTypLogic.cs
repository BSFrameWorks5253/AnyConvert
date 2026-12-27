using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → Typst.</summary>
public sealed class MhtmlToTypLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to Typst";
}
