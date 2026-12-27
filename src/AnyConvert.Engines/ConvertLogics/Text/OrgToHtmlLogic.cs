using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → HTML.</summary>
public sealed class OrgToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to HTML";
}
