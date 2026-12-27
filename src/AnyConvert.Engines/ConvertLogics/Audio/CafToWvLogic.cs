using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → WavPack.</summary>
public sealed class CafToWvLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to WavPack";
}
