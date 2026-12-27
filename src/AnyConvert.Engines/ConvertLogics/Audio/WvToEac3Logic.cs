using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → E-AC3.</summary>
public sealed class WvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to E-AC3";
}
