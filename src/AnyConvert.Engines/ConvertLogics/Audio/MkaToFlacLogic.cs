using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → FLAC.</summary>
public sealed class MkaToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to FLAC";
}
