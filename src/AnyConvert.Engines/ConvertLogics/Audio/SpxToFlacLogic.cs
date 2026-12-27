using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → FLAC.</summary>
public sealed class SpxToFlacLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to FLAC";
}
