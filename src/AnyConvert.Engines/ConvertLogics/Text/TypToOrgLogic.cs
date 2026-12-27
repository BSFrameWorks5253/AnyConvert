using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → Org.</summary>
public sealed class TypToOrgLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to Org";
}
