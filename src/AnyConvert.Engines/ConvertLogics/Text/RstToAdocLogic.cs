using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → AsciiDoc.</summary>
public sealed class RstToAdocLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to AsciiDoc";
}
