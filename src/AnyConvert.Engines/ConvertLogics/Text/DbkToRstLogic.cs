using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → reStructuredText.</summary>
public sealed class DbkToRstLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to reStructuredText";
}
