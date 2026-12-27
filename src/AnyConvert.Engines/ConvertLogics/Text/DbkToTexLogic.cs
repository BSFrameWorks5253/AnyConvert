using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → LaTeX.</summary>
public sealed class DbkToTexLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to LaTeX";
}
