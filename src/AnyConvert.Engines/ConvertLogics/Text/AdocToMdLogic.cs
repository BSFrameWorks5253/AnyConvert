using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → Markdown.</summary>
public sealed class AdocToMdLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to Markdown";
}
