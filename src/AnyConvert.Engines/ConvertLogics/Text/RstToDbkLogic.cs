using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for reStructuredText → DocBook.</summary>
public sealed class RstToDbkLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "reStructuredText to DocBook";
}
