using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → CBZ.</summary>
public sealed class LitToCbzLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to CBZ";
}
