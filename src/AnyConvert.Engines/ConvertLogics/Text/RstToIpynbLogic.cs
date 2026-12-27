using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → Jupyter.</summary>
public sealed class RstToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to Jupyter";
}
