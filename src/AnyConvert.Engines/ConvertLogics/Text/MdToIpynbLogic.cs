using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → Jupyter.</summary>
public sealed class MdToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to Jupyter";
}
