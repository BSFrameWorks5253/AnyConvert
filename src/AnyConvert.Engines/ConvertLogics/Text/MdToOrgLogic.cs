using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → Org.</summary>
public sealed class MdToOrgLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to Org";
}
