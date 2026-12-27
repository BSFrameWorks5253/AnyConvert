using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → TTA.</summary>
public sealed class WvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to TTA";
}
