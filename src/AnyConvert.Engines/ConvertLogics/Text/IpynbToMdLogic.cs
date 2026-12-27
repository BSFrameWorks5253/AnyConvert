using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → Markdown.</summary>
public sealed class IpynbToMdLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to Markdown";
}
