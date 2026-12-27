using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for HTML → Jupyter.</summary>
public sealed class HtmlToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "HTML to Jupyter";
}
