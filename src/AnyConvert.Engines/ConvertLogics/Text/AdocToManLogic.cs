using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → Man page.</summary>
public sealed class AdocToManLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to Man page";
}
