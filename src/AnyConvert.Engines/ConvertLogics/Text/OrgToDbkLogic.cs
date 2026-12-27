using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → DocBook.</summary>
public sealed class OrgToDbkLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to DocBook";
}
