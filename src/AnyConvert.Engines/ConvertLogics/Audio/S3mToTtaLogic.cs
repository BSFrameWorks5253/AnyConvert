using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for S3M (Scream Tracker 3 module) → TTA.</summary>
public sealed class S3mToTtaLogic : ConversionPairLogicBase
{
    public override string From => "s3m";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "S3M (Scream Tracker 3 module) to TTA";
}
