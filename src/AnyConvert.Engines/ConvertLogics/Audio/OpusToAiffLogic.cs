using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → AIFF.</summary>
public sealed class OpusToAiffLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to AIFF";
}
