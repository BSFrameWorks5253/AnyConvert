using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → E-AC3.</summary>
public sealed class AiffToEac3Logic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to E-AC3";
}
