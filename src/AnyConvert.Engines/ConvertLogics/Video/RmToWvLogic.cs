using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → WavPack.</summary>
public sealed class RmToWvLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to WavPack";
}
