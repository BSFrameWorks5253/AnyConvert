using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → LIT.</summary>
public sealed class MobiToLitLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to LIT";
}
