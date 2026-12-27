using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → Textile.</summary>
public sealed class RstToTextileLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to Textile";
}
