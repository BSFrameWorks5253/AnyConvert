using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → M4B.</summary>
public sealed class WvToM4bLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to M4B";
}
