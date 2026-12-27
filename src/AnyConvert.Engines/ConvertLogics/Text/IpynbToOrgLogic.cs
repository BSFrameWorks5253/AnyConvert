using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → Org.</summary>
public sealed class IpynbToOrgLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "org";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to Org";
}
