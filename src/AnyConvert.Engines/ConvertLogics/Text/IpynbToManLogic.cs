using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → Man page.</summary>
public sealed class IpynbToManLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to Man page";
}
