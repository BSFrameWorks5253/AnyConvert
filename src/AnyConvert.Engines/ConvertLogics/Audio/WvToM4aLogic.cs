using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → M4A.</summary>
public sealed class WvToM4aLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to M4A";
}
