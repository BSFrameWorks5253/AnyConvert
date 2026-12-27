using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → LIT.</summary>
public sealed class CbzToLitLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to LIT";
}
