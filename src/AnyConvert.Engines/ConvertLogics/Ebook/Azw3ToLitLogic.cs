using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW3 → LIT.</summary>
public sealed class Azw3ToLitLogic : ConversionPairLogicBase
{
    public override string From => "azw3";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW3 to LIT";
}
