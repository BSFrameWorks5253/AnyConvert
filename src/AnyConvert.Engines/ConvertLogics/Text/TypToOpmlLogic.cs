using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → OPML.</summary>
public sealed class TypToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to OPML";
}
