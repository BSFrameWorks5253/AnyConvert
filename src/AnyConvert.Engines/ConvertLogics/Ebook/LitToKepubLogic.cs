using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → KEPUB.</summary>
public sealed class LitToKepubLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to KEPUB";
}
