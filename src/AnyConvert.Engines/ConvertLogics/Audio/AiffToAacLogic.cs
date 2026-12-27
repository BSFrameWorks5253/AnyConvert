using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → AAC.</summary>
public sealed class AiffToAacLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to AAC";
}
