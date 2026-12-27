using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → DocBook.</summary>
public sealed class HtmlToDbkLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to DocBook";
}
