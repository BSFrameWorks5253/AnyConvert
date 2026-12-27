using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → RB.</summary>
public sealed class TcrToRbLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to RB";
}
