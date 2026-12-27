using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → CBR.</summary>
public sealed class PrcToCbrLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to CBR";
}
