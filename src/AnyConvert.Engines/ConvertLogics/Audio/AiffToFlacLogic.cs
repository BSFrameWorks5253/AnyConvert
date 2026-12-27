using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → FLAC.</summary>
public sealed class AiffToFlacLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to FLAC";
}
