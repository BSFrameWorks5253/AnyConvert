using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → WavPack.</summary>
public sealed class QtaToWvLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to WavPack";
}
