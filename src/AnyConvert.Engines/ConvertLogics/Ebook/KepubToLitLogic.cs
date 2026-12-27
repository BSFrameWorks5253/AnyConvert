using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → LIT.</summary>
public sealed class KepubToLitLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to LIT";
}
