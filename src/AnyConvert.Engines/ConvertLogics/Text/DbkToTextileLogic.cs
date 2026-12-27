using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → Textile.</summary>
public sealed class DbkToTextileLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to Textile";
}
