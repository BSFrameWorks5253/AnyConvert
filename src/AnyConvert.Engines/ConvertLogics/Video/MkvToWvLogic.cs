using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → WavPack.</summary>
public sealed class MkvToWvLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to WavPack";
}
