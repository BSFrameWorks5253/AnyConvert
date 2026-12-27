using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → AsciiDoc.</summary>
public sealed class OpmlToAdocLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to AsciiDoc";
}
