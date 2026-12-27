using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → AIFF.</summary>
public sealed class WvToAiffLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to AIFF";
}
