using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → KEPUB.</summary>
public sealed class SnbToKepubLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to KEPUB";
}
