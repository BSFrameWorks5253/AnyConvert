using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → WAV.</summary>
public sealed class ModToWavLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to WAV";
}
