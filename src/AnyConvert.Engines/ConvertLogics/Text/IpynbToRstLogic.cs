using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → reStructuredText.</summary>
public sealed class IpynbToRstLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to reStructuredText";
}
