using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CB7 → KEPUB.</summary>
public sealed class Cb7ToKepubLogic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CB7 to KEPUB";
}
