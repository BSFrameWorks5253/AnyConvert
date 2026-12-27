using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → OPML.</summary>
public sealed class ManToOpmlLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "opml";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to OPML";
}
