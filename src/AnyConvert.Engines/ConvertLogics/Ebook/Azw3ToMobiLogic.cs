using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW3 → MOBI.</summary>
public sealed class Azw3ToMobiLogic : ConversionPairLogicBase
{
    public override string From => "azw3";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW3 to MOBI";
}
