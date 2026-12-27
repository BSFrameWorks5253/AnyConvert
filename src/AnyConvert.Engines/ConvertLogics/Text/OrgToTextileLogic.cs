using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → Textile.</summary>
public sealed class OrgToTextileLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to Textile";
}
