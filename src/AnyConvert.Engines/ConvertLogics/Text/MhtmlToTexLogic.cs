using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → LaTeX.</summary>
public sealed class MhtmlToTexLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to LaTeX";
}
