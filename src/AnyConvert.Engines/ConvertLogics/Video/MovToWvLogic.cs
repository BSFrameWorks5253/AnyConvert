using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → WavPack.</summary>
public sealed class MovToWvLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to WavPack";
}
