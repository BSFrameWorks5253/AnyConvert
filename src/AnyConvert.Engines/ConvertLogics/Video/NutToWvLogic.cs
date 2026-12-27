using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → WavPack.</summary>
public sealed class NutToWvLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to WavPack";
}
