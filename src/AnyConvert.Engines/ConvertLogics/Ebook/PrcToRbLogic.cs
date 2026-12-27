using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → RB.</summary>
public sealed class PrcToRbLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to RB";
}
