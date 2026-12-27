using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → LIT.</summary>
public sealed class TcrToLitLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to LIT";
}
