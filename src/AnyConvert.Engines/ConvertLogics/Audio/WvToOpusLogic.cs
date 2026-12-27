using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → OPUS.</summary>
public sealed class WvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to OPUS";
}
