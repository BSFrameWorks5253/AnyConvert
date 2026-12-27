using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → WavPack.</summary>
public sealed class UsmToWvLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to WavPack";
}
