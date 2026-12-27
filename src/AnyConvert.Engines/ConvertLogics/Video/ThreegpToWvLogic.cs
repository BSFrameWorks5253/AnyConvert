using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → WavPack.</summary>
public sealed class ThreegpToWvLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to WavPack";
}
