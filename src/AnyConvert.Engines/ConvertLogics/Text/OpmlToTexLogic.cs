using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → LaTeX.</summary>
public sealed class OpmlToTexLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to LaTeX";
}
