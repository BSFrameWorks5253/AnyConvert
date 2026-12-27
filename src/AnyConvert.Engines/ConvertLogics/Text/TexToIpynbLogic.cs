using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for LaTeX → Jupyter.</summary>
public sealed class TexToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "LaTeX to Jupyter";
}
