using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → FLAC.</summary>
public sealed class OpusToFlacLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to FLAC";
}
