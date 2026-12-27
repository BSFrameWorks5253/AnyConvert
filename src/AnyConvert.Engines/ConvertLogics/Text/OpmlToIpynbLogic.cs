using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → Jupyter.</summary>
public sealed class OpmlToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to Jupyter";
}
