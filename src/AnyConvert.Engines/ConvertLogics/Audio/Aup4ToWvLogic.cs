using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → WavPack.</summary>
public sealed class Aup4ToWvLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to WavPack";
}
