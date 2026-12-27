using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → AsciiDoc.</summary>
public sealed class MhtmlToAdocLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to AsciiDoc";
}
