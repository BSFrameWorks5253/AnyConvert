using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → FLAC.</summary>
public sealed class AacToFlacLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to FLAC";
}
