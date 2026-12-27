using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → AIFF.</summary>
public sealed class W64ToAiffLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to AIFF";
}
