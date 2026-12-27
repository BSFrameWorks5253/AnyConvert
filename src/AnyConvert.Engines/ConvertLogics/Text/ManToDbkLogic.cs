using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → DocBook.</summary>
public sealed class ManToDbkLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to DocBook";
}
