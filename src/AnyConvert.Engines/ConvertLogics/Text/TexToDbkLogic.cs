using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → DocBook.</summary>
public sealed class TexToDbkLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "dbk";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to DocBook";
}
