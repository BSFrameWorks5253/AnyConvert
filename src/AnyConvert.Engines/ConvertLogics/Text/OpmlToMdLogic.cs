using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → Markdown.</summary>
public sealed class OpmlToMdLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to Markdown";
}
