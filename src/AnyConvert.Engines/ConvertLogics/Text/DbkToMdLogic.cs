using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → Markdown.</summary>
public sealed class DbkToMdLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to Markdown";
}
