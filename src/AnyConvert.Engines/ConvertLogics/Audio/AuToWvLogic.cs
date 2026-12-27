using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → WavPack.</summary>
public sealed class AuToWvLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to WavPack";
}
