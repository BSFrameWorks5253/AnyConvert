using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → M4R.</summary>
public sealed class WvToM4rLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to M4R";
}
