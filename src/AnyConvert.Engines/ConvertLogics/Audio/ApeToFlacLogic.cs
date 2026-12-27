using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → FLAC.</summary>
public sealed class ApeToFlacLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to FLAC";
}
