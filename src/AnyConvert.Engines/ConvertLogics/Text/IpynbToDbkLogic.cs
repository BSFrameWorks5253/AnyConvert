using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → DocBook.</summary>
public sealed class IpynbToDbkLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to DocBook";
}
