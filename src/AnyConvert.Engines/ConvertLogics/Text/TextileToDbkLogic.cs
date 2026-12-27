using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → DocBook.</summary>
public sealed class TextileToDbkLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to DocBook";
}
