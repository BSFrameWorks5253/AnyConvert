using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → RB.</summary>
public sealed class AzwToRbLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to RB";
}
