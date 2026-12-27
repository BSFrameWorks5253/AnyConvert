using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → Markdown.</summary>
public sealed class OrgToMdLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to Markdown";
}
