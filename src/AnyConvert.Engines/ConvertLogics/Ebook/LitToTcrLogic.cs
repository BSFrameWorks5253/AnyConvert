using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → TCR.</summary>
public sealed class LitToTcrLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to TCR";
}
