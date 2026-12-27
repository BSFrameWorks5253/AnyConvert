using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → Org.</summary>
public sealed class TexToOrgLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to Org";
}
