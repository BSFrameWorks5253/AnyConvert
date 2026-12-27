using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → OGG.</summary>
public sealed class WvToOggLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to OGG";
}
