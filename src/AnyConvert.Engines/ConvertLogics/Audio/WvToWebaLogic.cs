using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → WEBA.</summary>
public sealed class WvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to WEBA";
}
