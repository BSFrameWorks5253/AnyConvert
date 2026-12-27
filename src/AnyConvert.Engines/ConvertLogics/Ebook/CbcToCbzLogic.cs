using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → CBZ.</summary>
public sealed class CbcToCbzLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to CBZ";
}
