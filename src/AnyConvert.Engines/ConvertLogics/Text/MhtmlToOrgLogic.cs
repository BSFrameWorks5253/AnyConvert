using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → Org.</summary>
public sealed class MhtmlToOrgLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to Org";
}
