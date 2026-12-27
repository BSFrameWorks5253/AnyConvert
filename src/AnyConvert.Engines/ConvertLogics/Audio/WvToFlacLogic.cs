using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → FLAC.</summary>
public sealed class WvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to FLAC";
}
