using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → LIT.</summary>
public sealed class PrcToLitLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to LIT";
}
