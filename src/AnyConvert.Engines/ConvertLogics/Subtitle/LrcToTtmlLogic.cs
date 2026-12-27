using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for LRC → TTML.</summary>
public sealed class LrcToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "lrc";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "LRC to TTML";
}
