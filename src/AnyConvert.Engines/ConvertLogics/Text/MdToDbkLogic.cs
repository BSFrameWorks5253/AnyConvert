using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → DocBook.</summary>
public sealed class MdToDbkLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to DocBook";
}
