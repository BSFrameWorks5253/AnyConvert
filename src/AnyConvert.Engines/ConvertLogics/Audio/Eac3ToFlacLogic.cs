using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → FLAC.</summary>
public sealed class Eac3ToFlacLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to FLAC";
}
