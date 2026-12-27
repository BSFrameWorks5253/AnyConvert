using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → RB.</summary>
public sealed class CbzToRbLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to RB";
}
