using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → reStructuredText.</summary>
public sealed class AdocToRstLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to reStructuredText";
}
