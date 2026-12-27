using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → OPML.</summary>
public sealed class MdToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to OPML";
}
