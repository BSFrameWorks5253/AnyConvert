using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → CBR.</summary>
public sealed class CbtToCbrLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to CBR";
}
