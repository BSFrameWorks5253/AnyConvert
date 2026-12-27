using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → WavPack.</summary>
public sealed class DffToWvLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to WavPack";
}
