using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → AIFF.</summary>
public sealed class Eac3ToAiffLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to AIFF";
}
