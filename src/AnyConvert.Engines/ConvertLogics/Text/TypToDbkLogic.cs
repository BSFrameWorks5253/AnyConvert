using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → DocBook.</summary>
public sealed class TypToDbkLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to DocBook";
}
