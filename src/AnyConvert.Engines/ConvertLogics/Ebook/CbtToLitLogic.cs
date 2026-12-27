using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → LIT.</summary>
public sealed class CbtToLitLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to LIT";
}
