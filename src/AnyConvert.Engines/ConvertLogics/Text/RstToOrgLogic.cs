using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → Org.</summary>
public sealed class RstToOrgLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to Org";
}
