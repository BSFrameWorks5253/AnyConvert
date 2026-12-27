using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → AsciiDoc.</summary>
public sealed class IpynbToAdocLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to AsciiDoc";
}
