using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → OPML.</summary>
public sealed class RstToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to OPML";
}
