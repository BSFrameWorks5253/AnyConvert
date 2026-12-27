using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for S3M (Scream Tracker 3 module) → WAV.</summary>
public sealed class S3mToWavLogic : ConversionPairLogicBase
{
    public override string From => "s3m";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "S3M (Scream Tracker 3 module) to WAV";
}
