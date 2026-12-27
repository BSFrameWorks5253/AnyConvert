using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → FLAC.</summary>
public sealed class MpcToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to FLAC";
}
