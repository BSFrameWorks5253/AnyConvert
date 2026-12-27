using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → HTML.</summary>
public sealed class AdocToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to HTML";
}
