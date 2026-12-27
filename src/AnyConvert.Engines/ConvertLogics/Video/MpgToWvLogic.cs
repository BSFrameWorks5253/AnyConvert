using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → WavPack.</summary>
public sealed class MpgToWvLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to WavPack";
}
