using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW3 → CBZ.</summary>
public sealed class Azw3ToCbzLogic : ConversionPairLogicBase
{
    public override string From => "azw3";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW3 to CBZ";
}
