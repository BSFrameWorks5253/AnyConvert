using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → FLAC.</summary>
public sealed class CafToFlacLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to FLAC";
}
