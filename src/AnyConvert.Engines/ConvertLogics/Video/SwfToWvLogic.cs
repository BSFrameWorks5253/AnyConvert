using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → WavPack.</summary>
public sealed class SwfToWvLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to WavPack";
}
