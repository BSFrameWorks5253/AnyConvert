using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → FLAC.</summary>
public sealed class AuToFlacLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to FLAC";
}
