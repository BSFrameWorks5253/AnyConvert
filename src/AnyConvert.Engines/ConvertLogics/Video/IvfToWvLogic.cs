using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → WavPack.</summary>
public sealed class IvfToWvLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to WavPack";
}
