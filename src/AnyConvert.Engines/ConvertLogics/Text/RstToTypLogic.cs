using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → Typst.</summary>
public sealed class RstToTypLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to Typst";
}
