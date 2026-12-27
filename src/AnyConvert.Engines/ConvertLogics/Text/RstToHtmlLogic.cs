using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → HTML.</summary>
public sealed class RstToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to HTML";
}
