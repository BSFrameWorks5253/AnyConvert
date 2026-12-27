using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for TTML → LRC.</summary>
public sealed class TtmlToLrcLogic : ConversionPairLogicBase
{
    public override string From => "ttml";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "TTML to LRC";
}
