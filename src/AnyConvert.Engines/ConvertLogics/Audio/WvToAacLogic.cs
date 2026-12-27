using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → AAC.</summary>
public sealed class WvToAacLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to AAC";
}
