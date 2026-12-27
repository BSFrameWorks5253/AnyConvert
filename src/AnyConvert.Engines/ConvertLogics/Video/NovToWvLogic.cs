using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → WavPack.</summary>
public sealed class NovToWvLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to WavPack";
}
