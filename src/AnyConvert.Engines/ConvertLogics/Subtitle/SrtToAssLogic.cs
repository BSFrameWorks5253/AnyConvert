using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SRT → ASS.</summary>
public sealed class SrtToAssLogic : ConversionPairLogicBase
{
    public override string From => "srt";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SRT to ASS";
}
