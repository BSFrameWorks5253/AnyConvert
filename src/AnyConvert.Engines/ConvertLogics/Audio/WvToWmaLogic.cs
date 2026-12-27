using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → WMA.</summary>
public sealed class WvToWmaLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to WMA";
}
