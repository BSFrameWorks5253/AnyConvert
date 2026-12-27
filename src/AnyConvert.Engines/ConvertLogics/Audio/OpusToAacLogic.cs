using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → AAC.</summary>
public sealed class OpusToAacLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to AAC";
}
