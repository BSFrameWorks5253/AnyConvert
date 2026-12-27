using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → WavPack.</summary>
public sealed class TakToWvLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to WavPack";
}
