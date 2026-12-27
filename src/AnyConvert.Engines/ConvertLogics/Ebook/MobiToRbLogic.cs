using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → RB.</summary>
public sealed class MobiToRbLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to RB";
}
