using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → KEPUB.</summary>
public sealed class CbcToKepubLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to KEPUB";
}
