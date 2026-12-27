using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → KEPUB.</summary>
public sealed class CbtToKepubLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to KEPUB";
}
