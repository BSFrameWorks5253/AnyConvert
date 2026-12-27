using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Jupyter → OPML.</summary>
public sealed class IpynbToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Jupyter to OPML";
}
