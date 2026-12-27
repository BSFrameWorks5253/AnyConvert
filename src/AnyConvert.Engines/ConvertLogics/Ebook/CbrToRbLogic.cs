using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → RB.</summary>
public sealed class CbrToRbLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to RB";
}
