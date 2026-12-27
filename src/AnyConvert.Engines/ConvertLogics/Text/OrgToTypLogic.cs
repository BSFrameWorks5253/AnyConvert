using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → Typst.</summary>
public sealed class OrgToTypLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to Typst";
}
