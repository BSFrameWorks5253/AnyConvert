using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → Jupyter.</summary>
public sealed class MhtmlToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to Jupyter";
}
