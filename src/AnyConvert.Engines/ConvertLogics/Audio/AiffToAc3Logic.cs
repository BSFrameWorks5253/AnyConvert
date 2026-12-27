using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → AC3.</summary>
public sealed class AiffToAc3Logic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to AC3";
}
