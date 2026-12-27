using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Typst → Jupyter.</summary>
public sealed class TypToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Typst to Jupyter";
}
