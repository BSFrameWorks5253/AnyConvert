using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for S3M (Scream Tracker 3 module) → MusicXML.</summary>
public sealed class S3mToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "s3m";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "S3M (Scream Tracker 3 module) to MusicXML";
}
