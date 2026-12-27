using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → Textile.</summary>
public sealed class TypToTextileLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to Textile";
}
