using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → CBR.</summary>
public sealed class KepubToCbrLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to CBR";
}
