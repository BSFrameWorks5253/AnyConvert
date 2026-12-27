using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → Markdown.</summary>
public sealed class TypToMdLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to Markdown";
}
