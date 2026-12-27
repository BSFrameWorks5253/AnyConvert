using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW4 → CBR.</summary>
public sealed class Azw4ToCbrLogic : ConversionPairLogicBase
{
    public override string From => "azw4";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW4 to CBR";
}
