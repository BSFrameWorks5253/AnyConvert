using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → Textile.</summary>
public sealed class AdocToTextileLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to Textile";
}
