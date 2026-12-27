using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → OPML.</summary>
public sealed class MhtmlToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to OPML";
}
