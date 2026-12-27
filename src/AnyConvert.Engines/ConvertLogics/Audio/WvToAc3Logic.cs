using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → AC3.</summary>
public sealed class WvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to AC3";
}
