using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → KEPUB.</summary>
public sealed class PrcToKepubLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to KEPUB";
}
