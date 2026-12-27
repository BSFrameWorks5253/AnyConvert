using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → LIT.</summary>
public sealed class CbrToLitLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to LIT";
}
