using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → WavPack.</summary>
public sealed class ApeToWvLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to WavPack";
}
