using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → OPML.</summary>
public sealed class TexToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to OPML";
}
