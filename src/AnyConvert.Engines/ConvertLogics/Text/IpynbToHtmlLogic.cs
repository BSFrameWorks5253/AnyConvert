using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → HTML.</summary>
public sealed class IpynbToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to HTML";
}
