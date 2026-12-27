using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → Textile.</summary>
public sealed class IpynbToTextileLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to Textile";
}
