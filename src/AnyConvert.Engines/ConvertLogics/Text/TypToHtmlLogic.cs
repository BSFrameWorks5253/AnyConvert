using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → HTML.</summary>
public sealed class TypToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to HTML";
}
