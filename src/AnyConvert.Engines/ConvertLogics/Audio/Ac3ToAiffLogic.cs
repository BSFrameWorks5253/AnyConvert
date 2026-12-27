using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → AIFF.</summary>
public sealed class Ac3ToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to AIFF";
}
