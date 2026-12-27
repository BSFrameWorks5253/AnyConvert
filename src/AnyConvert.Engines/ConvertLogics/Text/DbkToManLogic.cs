using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → Man page.</summary>
public sealed class DbkToManLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to Man page";
}
