using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → CBR.</summary>
public sealed class CbcToCbrLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to CBR";
}
