using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → FLAC.</summary>
public sealed class OggToFlacLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to FLAC";
}
