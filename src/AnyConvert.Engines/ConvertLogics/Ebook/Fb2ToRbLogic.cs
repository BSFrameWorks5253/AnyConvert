using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → RB.</summary>
public sealed class Fb2ToRbLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to RB";
}
