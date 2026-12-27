using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → Man page.</summary>
public sealed class OrgToManLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to Man page";
}
