using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → Jupyter.</summary>
public sealed class TextileToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to Jupyter";
}
