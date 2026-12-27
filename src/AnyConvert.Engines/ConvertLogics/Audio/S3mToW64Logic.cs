using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for S3M (Scream Tracker 3 module) → W64.</summary>
public sealed class S3mToW64Logic : ConversionPairLogicBase
{
    public override string From => "s3m";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "S3M (Scream Tracker 3 module) to W64";
}
