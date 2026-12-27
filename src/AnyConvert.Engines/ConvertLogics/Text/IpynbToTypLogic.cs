using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → Typst.</summary>
public sealed class IpynbToTypLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "typ";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to Typst";
}
