using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → Typst.</summary>
public sealed class ManToTypLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to Typst";
}
