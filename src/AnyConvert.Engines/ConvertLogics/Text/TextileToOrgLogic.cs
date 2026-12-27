using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → Org.</summary>
public sealed class TextileToOrgLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to Org";
}
