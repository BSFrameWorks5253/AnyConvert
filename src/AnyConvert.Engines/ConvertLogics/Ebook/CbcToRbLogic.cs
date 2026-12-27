using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → RB.</summary>
public sealed class CbcToRbLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to RB";
}
