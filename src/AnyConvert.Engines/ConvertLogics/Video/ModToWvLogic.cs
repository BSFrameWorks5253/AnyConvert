using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → WavPack.</summary>
public sealed class ModToWvLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to WavPack";
}
