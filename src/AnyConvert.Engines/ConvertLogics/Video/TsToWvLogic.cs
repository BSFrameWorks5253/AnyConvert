using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → WavPack.</summary>
public sealed class TsToWvLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to WavPack";
}
