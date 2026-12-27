using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → Jupyter.</summary>
public sealed class ManToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to Jupyter";
}
