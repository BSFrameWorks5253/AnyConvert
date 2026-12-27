using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for OPML → Man page.</summary>
public sealed class OpmlToManLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "OPML to Man page";
}
