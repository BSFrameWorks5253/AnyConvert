using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → reStructuredText.</summary>
public sealed class OrgToRstLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to reStructuredText";
}
