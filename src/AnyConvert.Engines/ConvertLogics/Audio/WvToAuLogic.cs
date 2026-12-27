using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → AU.</summary>
public sealed class WvToAuLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to AU";
}
