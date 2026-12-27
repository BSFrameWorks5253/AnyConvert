using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → Man page.</summary>
public sealed class RstToManLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to Man page";
}
