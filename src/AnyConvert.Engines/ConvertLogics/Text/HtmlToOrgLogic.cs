using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → Org.</summary>
public sealed class HtmlToOrgLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to Org";
}
