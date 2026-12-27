using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → DocBook.</summary>
public sealed class MhtmlToDbkLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to DocBook";
}
