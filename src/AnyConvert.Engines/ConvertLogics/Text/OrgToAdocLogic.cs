using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → AsciiDoc.</summary>
public sealed class OrgToAdocLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to AsciiDoc";
}
