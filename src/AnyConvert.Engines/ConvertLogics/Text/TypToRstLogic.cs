using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → reStructuredText.</summary>
public sealed class TypToRstLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to reStructuredText";
}
