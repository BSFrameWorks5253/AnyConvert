using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → CBZ.</summary>
public sealed class CbtToCbzLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to CBZ";
}
