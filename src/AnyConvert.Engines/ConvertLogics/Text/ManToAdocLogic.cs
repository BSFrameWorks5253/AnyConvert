using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → AsciiDoc.</summary>
public sealed class ManToAdocLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to AsciiDoc";
}
