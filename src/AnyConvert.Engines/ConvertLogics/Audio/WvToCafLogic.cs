using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → CAF.</summary>
public sealed class WvToCafLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to CAF";
}
