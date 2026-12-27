using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → WavPack.</summary>
public sealed class TtaToWvLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to WavPack";
}
