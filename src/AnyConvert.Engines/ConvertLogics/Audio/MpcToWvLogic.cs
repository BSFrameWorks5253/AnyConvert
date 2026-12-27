using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → WavPack.</summary>
public sealed class MpcToWvLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to WavPack";
}
