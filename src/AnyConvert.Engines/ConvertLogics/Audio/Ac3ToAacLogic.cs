using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → AAC.</summary>
public sealed class Ac3ToAacLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to AAC";
}
