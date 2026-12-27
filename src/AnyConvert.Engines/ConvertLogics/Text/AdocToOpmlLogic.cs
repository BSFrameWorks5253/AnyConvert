using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → OPML.</summary>
public sealed class AdocToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to OPML";
}
