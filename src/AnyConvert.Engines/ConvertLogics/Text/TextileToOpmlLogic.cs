using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → OPML.</summary>
public sealed class TextileToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to OPML";
}
