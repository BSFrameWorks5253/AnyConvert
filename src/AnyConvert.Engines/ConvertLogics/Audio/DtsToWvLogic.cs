using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → WavPack.</summary>
public sealed class DtsToWvLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to WavPack";
}
