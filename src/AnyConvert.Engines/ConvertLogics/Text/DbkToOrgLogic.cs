using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → Org.</summary>
public sealed class DbkToOrgLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to Org";
}
