using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → reStructuredText.</summary>
public sealed class OpmlToRstLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to reStructuredText";
}
