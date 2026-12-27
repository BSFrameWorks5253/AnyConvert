using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → LaTeX.</summary>
public sealed class OrgToTexLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to LaTeX";
}
