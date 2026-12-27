using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SRT → LRC.</summary>
public sealed class SrtToLrcLogic : ConversionPairLogicBase
{
    public override string From => "srt";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SRT to LRC";
}
