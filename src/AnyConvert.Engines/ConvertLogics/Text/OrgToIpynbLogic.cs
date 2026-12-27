using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Org → Jupyter.</summary>
public sealed class OrgToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Org to Jupyter";
}
