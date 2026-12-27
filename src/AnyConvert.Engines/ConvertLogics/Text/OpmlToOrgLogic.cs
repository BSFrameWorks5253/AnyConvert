using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → Org.</summary>
public sealed class OpmlToOrgLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to Org";
}
