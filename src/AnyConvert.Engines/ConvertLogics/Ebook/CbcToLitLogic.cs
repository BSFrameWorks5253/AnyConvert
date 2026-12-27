using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → LIT.</summary>
public sealed class CbcToLitLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to LIT";
}
