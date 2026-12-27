using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → LaTeX.</summary>
public sealed class IpynbToTexLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to LaTeX";
}
