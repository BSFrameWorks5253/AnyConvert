using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → OPML.</summary>
public sealed class OrgToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to OPML";
}
