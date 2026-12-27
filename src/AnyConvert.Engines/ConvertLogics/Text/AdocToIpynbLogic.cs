using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for AsciiDoc → Jupyter.</summary>
public sealed class AdocToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "AsciiDoc to Jupyter";
}
