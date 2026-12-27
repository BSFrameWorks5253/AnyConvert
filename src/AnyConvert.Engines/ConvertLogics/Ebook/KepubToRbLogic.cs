using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → RB.</summary>
public sealed class KepubToRbLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to RB";
}
