using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → MP2.</summary>
public sealed class WvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to MP2";
}
