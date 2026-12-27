using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → Man page.</summary>
public sealed class TypToManLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to Man page";
}
